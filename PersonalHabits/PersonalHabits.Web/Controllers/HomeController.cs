using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PersonalHabits.Domain.Entities;
using PersonalHabits.Infrastructure.Data;
using PersonalHabits.Web.Models;
using PersonalHabits.Web.Models.Habits;
using PersonalHabits.Web.Services;
using System.Net;
using System.Xml.Linq;
using System.Text.RegularExpressions;

namespace PersonalHabits.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IBmiTipsService _bmiTipsService;         // ✅ tips accordion + cache
        private readonly IBmiInsightService _bmiInsightService;   // ✅ so sánh lịch sử BMI

        public HomeController(
            AppDbContext context,
            UserManager<IdentityUser> userManager,
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory,
            IBmiTipsService bmiTipsService,
           IBmiInsightService bmiInsightService)
        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
            _bmiTipsService = bmiTipsService;
            _bmiInsightService = bmiInsightService;
        }

        // ===================== TRANG CHỦ =====================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Nếu Admin lỡ bấm vào Home của user thì sign-out để quay về trang đúng
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var today = DateTime.Today;

            var todayStat = await _context.UserStats
                .FirstOrDefaultAsync(s => s.UserId == user.Id && s.Date == today);

            ViewBag.TodayHabitScore = todayStat?.HabitScore ?? 0;

            var last7 = await _context.UserStats
                .Where(s => s.UserId == user.Id)
                .OrderByDescending(s => s.Date)
                .Take(7)
                .OrderBy(s => s.Date)
                .ToListAsync();

            ViewBag.ChartLabels = JsonSerializer.Serialize(
                last7.Select(s => s.Date.ToString("dd/MM")).ToArray()
            );

            ViewBag.ChartData = JsonSerializer.Serialize(
                last7.Select(s => s.HabitScore).ToArray()
            );

            // Lấy bài báo sức khỏe cho trang chủ
            var articles = await FetchRelatedArticlesAsync(null);
            ViewBag.RelatedArticles = articles;

            return View();
        }

        // ===================== BMI – GET =====================
        [HttpGet]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Bmi(int page = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            if (page < 1) page = 1;

            const int pageSize = 10;

            var vm = new BmiViewModel
            {
                CurrentPage = page
            };

            // Placeholder mặc định (không tự đổ vào ô input)
            var profile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            if (profile != null)
            {
                ViewBag.DefaultHeight = profile.DefaultHeightCm;
                ViewBag.DefaultWeight = profile.DefaultWeightKg;
            }

            // Lịch sử BMI có phân trang
            var (items, totalCount) = await LoadHistoryPaged(user.Id, page, pageSize);
            vm.History = items;
            vm.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // ✅ Default text khi chưa tính BMI (KHÔNG set Category để vòng tròn hiển thị "-")
            EnsureBmiDefaults(vm);

            // ✅ Insight theo lịch sử
            await _bmiInsightService.ApplyInsightAsync(user.Id, vm.Bmi, vm);

            // ✅ Tips chung
            _bmiTipsService.ApplyTips(vm);

            // ✅ GroupKey highlight accordion
            vm.BmiGroupKey = ToBmiGroupKey(vm.Bmi);

            return View("~/Views/Home/Bmi.cshtml", vm);
        }

        // ===================== BMI – POST =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bmi(BmiViewModel model, int page = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            const int pageSize = 10;

            // Helper: load history để view không bị trống
            async Task LoadHistoryIntoModel()
            {
                var (items, total) = await LoadHistoryPaged(user.Id, page, pageSize);
                model.History = items;
                model.CurrentPage = page;
                model.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            }

            if (!ModelState.IsValid)
            {
                await LoadHistoryIntoModel();
                EnsureBmiDefaults(model);
                await _bmiInsightService.ApplyInsightAsync(user.Id, model.Bmi, model);
                _bmiTipsService.ApplyTips(model);
                model.BmiGroupKey = ToBmiGroupKey(model.Bmi);
                return View(model);
            }

            if (!model.HeightCm.HasValue || model.HeightCm.Value <= 0 ||
                !model.WeightKg.HasValue || model.WeightKg.Value <= 0)
            {
                ModelState.AddModelError("", "Chiều cao và cân nặng phải lớn hơn 0.");
                await LoadHistoryIntoModel();
                EnsureBmiDefaults(model);
                await _bmiInsightService.ApplyInsightAsync(user.Id, model.Bmi, model);
                _bmiTipsService.ApplyTips(model);
                model.BmiGroupKey = ToBmiGroupKey(model.Bmi);
                return View(model);
            }

            // ===== TÍNH BMI =====
            var heightM = model.HeightCm.Value / 100m;
            var bmiValue = Math.Round(model.WeightKg.Value / (heightM * heightM), 2);

            string category;
            string risk;
            string meaning;
            var lifestyleTips = new List<string>();

            if (bmiValue < 18.5m)
            {
                category = "Thiếu cân";
                risk = "Nguy cơ thiếu dinh dưỡng, suy nhược và giảm sức đề kháng.";

                meaning =
                    "Chỉ số BMI của bạn đang ở mức <strong>thiếu cân</strong>. " +
                    "Cơ thể có thể thiếu năng lượng và dưỡng chất cần thiết để hoạt động tối ưu. " +
                    "Bạn nên theo dõi sức khỏe và trao đổi với bác sĩ nếu có sụt cân nhanh, mệt mỏi kéo dài.";

                lifestyleTips.Add("Tăng khẩu phần đạm lành mạnh: thịt nạc, cá, trứng, sữa chua, đậu phụ, các loại hạt.");
                lifestyleTips.Add("Thêm 1–2 bữa phụ lành mạnh (sữa, sữa chua, sinh tố ít đường, hạt) vào ngày.");
                lifestyleTips.Add("Không bỏ bữa sáng và hạn chế để bụng quá đói trong thời gian dài.");
                lifestyleTips.Add("Kết hợp tập luyện nhẹ nhàng (đi bộ, yoga, bài tập tăng cơ nhẹ) để ăn ngon miệng và giữ cơ bắp.");
            }
            else if (bmiValue < 25m)
            {
                category = "Bình thường";
                risk = "Sức khỏe tổng quan tốt, hãy duy trì lối sống hiện tại.";

                meaning =
                    "Chỉ số BMI của bạn nằm trong vùng <strong>bình thường</strong>. " +
                    "Đây là khoảng BMI được xem là tối ưu cho đa số người trưởng thành. " +
                    "Hãy cố gắng duy trì thói quen ăn uống cân bằng, vận động đều và ngủ đủ giấc.";

                lifestyleTips.Add("Giữ khẩu phần cân bằng: 1/2 đĩa là rau củ, 1/4 đạm nạc, 1/4 tinh bột tốt (gạo lứt, khoai, yến mạch).");
                lifestyleTips.Add("Duy trì ít nhất 150 phút vận động cường độ vừa mỗi tuần (đi bộ nhanh, đạp xe, bơi...).");
                lifestyleTips.Add("Hạn chế dần đồ uống có đường, đồ chiên rán và thức ăn nhanh để tránh tăng cân theo thời gian.");
                lifestyleTips.Add("Ngủ 7–9 giờ mỗi đêm, quản lý stress bằng thư giãn, đọc sách, thiền hoặc hoạt động yêu thích.");
            }
            else if (bmiValue < 30m)
            {
                category = "Thừa cân";
                risk = "Nguy cơ tăng mỡ máu, huyết áp cao và bệnh tim mạch.";

                meaning =
                    "Chỉ số BMI cho thấy bạn đang ở mức <strong>thừa cân</strong>. " +
                    "Nguy cơ mắc các bệnh chuyển hóa như tăng huyết áp, mỡ máu, tiểu đường type 2 có thể cao hơn bình thường. " +
                    "Thay đổi dần thói quen ăn uống và tăng vận động sẽ giúp BMI tiến về vùng khỏe mạnh.";

                lifestyleTips.Add("Giảm dần khẩu phần tinh bột tinh chế (cơm trắng, bánh mì trắng, mì gói) và tăng rau xanh, trái cây ít ngọt.");
                lifestyleTips.Add("Hạn chế tối đa nước ngọt, trà sữa, bánh kẹo, đồ chiên và thức ăn nhanh.");
                lifestyleTips.Add("Đặt mục tiêu vận động 150–300 phút/tuần: đi bộ nhanh, leo cầu thang, cardio nhẹ.");
                lifestyleTips.Add("Theo dõi cân nặng và vòng bụng 1–2 tuần/lần để thấy rõ xu hướng thay đổi.");
            }
            else
            {
                category = "Béo phì";
                risk = "Nguy cơ cao mắc bệnh tim mạch, tiểu đường type 2 và đột quỵ.";

                meaning =
                    "Chỉ số BMI của bạn đang ở vùng <strong>béo phì</strong>. " +
                    "Nguy cơ mắc bệnh tim mạch, tiểu đường, gan nhiễm mỡ và nhiều biến chứng khác tăng rõ rệt. " +
                    "Bạn nên xây dựng kế hoạch giảm cân từng bước, an toàn và bền vững; tốt nhất nên có sự tư vấn của bác sĩ.";

                lifestyleTips.Add("Bắt đầu bằng việc giảm khoảng 300–500 kcal/ngày so với hiện tại, tránh nhịn ăn cực đoan.");
                lifestyleTips.Add("Ưu tiên ăn tại nhà, nấu luộc/hấp/áp chảo, hạn chế món chiên ngập dầu và đồ chế biến sẵn.");
                lifestyleTips.Add("Tăng vận động từ từ: đi bộ nhẹ 10–15 phút/ngày rồi tăng lên 30–40 phút khi cơ thể quen dần.");
                lifestyleTips.Add("Theo dõi huyết áp, đường huyết, mỡ máu định kỳ; trao đổi với bác sĩ về kế hoạch giảm cân phù hợp.");
            }

            model.Bmi = bmiValue;
            model.Category = category;
            model.Risk = risk;
            model.MeaningText = meaning;
            model.LifestyleTips = lifestyleTips;

            // Plan theo BMI + giới tính
            var profileDb = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
            var gender = profileDb?.Gender;

            var plan = BmiAdviceService.BuildDailyPlan(bmiValue, gender);
            model.HabitPlan = plan;
            model.DietAdvice = plan.DietAdvice;
            model.WorkoutAdvice = plan.WorkoutAdvice;

            // ✅ 1) Insight (dựa trên history trước khi lưu record mới)
            await _bmiInsightService.ApplyInsightAsync(user.Id, model.Bmi, model);

            // ✅ 2) Tips (có thể dựa DeltaBmi để làm “động” + cache)
            _bmiTipsService.ApplyTips(model);

            // ✅ 3) GroupKey highlight
            model.BmiGroupKey = ToBmiGroupKey(model.Bmi);

            // Lưu lịch sử BMI
            var record = new BmiRecord
            {
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                HeightCm = model.HeightCm.Value,
                WeightKg = model.WeightKg.Value,
                Bmi = bmiValue,
                Category = category,
                Risk = risk
            };
            _context.BmiRecords.Add(record);

            // Cập nhật default height/weight
            if (profileDb != null)
            {
                profileDb.DefaultHeightCm = model.HeightCm.Value;
                profileDb.DefaultWeightKg = model.WeightKg.Value;
                _context.UserProfiles.Update(profileDb);
            }

            await _context.SaveChangesAsync();

            // Nạp lại lịch sử phân trang
            await LoadHistoryIntoModel();

            // Reset ô nhập về trống
            model.HeightCm = null;
            model.WeightKg = null;
            ModelState.Remove(nameof(BmiViewModel.HeightCm));
            ModelState.Remove(nameof(BmiViewModel.WeightKg));

            return View("~/Views/Home/Bmi.cshtml", model);
        }

        // ===================== Helpers (BMI) =====================
        private static string ToBmiGroupKey(decimal? bmi)
        {
            if (!bmi.HasValue) return "unknown";
            if (bmi.Value < 18.5m) return "under";
            if (bmi.Value < 25m) return "normal";
            if (bmi.Value < 30m) return "over";
            return "obese";
        }

        private static void EnsureBmiDefaults(BmiViewModel model)
        {
            if (model == null) return;

            // model.Category giữ null để UI vòng tròn hiển thị "-"
            model.Risk ??= "Hãy nhập chiều cao và cân nặng để đánh giá nguy cơ và nhận gợi ý chi tiết.";
            model.MeaningText ??=
                "Chỉ số BMI giúp bạn ước lượng mức độ gầy – bình thường – thừa cân của cơ thể. " +
                "Hãy nhập chiều cao và cân nặng để hệ thống tính BMI, từ đó đưa ra các gợi ý chế độ ăn uống " +
                "và luyện tập phù hợp hơn với thể trạng của bạn.";
        }

        // ===================== LỊCH SỬ BMI – PHÂN TRANG =====================
        private async Task<(List<BmiHistoryItem> Items, int TotalCount)> LoadHistoryPaged(
            string userId,
            int page,
            int pageSize)
        {
            if (page < 1) page = 1;

            var query = _context.BmiRecords
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt);

            var total = await query.CountAsync();

            var records = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var items = records.Select(b => new BmiHistoryItem
            {
                Id = b.Id,                 // ⚠️ nhớ thêm Id vào BmiHistoryItem
                CreatedAt = b.CreatedAt,
                Bmi = b.Bmi,
                Category = b.Category,
                HeightCm = b.HeightCm,
                WeightKg = b.WeightKg,
                Risk = b.Risk
            }).ToList();

            return (items, total);
        }

        // ===================== ÁP DỤNG HABIT PLAN TỪ BMI =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyHabitPlan(decimal bmi)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            var gender = profile?.Gender;

            var plan = BmiAdviceService.BuildDailyPlan(bmi, gender);
            var today = DateOnly.FromDateTime(DateTime.Today);

            // Kiểm tra đã có HabitEntry hôm nay chưa
            bool existed = await _context.HabitEntries
                .AnyAsync(h => h.UserId == user.Id && h.Date == today);

            if (existed)
            {
                TempData["Success"] = "ℹ Bạn đã có nhật ký hôm nay — không thể tạo thêm.";
                return RedirectToAction(nameof(Bmi));
            }

            var entry = new HabitEntry
            {
                UserId = user.Id,
                Date = today,
                SleepHours = plan.SleepHours,
                WorkoutMinutes = plan.WorkoutMinutes,
                WaterMl = plan.WaterMl,
                DietNote = plan.DietAdvice,
                OtherNotes = plan.ExtraNote
            };

            _context.HabitEntries.Add(entry);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Đã áp dụng chế độ gợi ý vào nhật ký thói quen hôm nay!";
            return RedirectToAction(nameof(Bmi));
        }

        // ===================== BMI DETAIL (USER) =====================
        [HttpGet]
        public async Task<IActionResult> BmiDetail(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var record = await _context.BmiRecords
                .Where(b => b.Id == id && b.UserId == user.Id)
                .FirstOrDefaultAsync();

            if (record == null)
                return NotFound();

            return View(record);
        }

        // ===================== THÓI QUEN & ĂN UỐNG – GET =====================
        [HttpGet]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Habit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var today = DateOnly.FromDateTime(DateTime.Today);

            var habit = await _context.HabitEntries
                .FirstOrDefaultAsync(h => h.UserId == user.Id && h.Date == today);

            // ViewModel: form luôn trống khi load trang
            var vm = new HabitViewModel
            {
                Date = today,
                HasEntry = habit != null,
                SleepHours = null,
                WorkoutMinutes = null,
                WaterMl = null,
                DietNote = null,
                OtherNotes = null
            };

            // Dữ liệu card "Tóm tắt hôm nay"
            if (habit != null)
            {
                ViewBag.SummarySleep = habit.SleepHours;
                ViewBag.SummaryWorkout = habit.WorkoutMinutes;
                ViewBag.SummaryWaterMl = habit.WaterMl;

                ViewBag.DietNoteToday = habit.DietNote;
                ViewBag.WorkoutNoteToday = habit.OtherNotes;
            }

            var last7 = await _context.HabitEntries
                .Where(h => h.UserId == user.Id)
                .OrderByDescending(h => h.Date)
                .Take(7)
                .OrderBy(h => h.Date)
                .ToListAsync();

            if (!last7.Any())
            {
                ViewBag.SleepAvg = null;
                ViewBag.WorkoutAvg = null;
                ViewBag.WaterAvg = null;
                ViewBag.SleepComment = "";
                ViewBag.WorkoutComment = "";
                ViewBag.WaterComment = "";

                ViewBag.HabitChartLabels = JsonSerializer.Serialize(Array.Empty<string>());
                ViewBag.SleepSeries = JsonSerializer.Serialize(Array.Empty<decimal>());
                ViewBag.WorkoutSeries = JsonSerializer.Serialize(Array.Empty<int>());
                ViewBag.WaterSeries = JsonSerializer.Serialize(Array.Empty<int>());

                return View(vm);
            }

            var sleepVals = last7.Where(h => h.SleepHours.HasValue).Select(h => h.SleepHours!.Value).ToList();
            var workoutVals = last7.Where(h => h.WorkoutMinutes.HasValue).Select(h => h.WorkoutMinutes!.Value).ToList();
            var waterVals = last7.Where(h => h.WaterMl.HasValue).Select(h => h.WaterMl!.Value).ToList();

            decimal sleepAvg = sleepVals.Any() ? Math.Round(sleepVals.Average(), 1) : 0m;
            double workoutAvg = workoutVals.Any() ? Math.Round(workoutVals.Average(), 1) : 0;
            double waterAvg = waterVals.Any() ? Math.Round(waterVals.Average(), 1) : 0;

            ViewBag.SleepAvg = sleepAvg;
            ViewBag.WorkoutAvg = workoutAvg;
            ViewBag.WaterAvg = waterAvg;

            if (sleepAvg == 0) ViewBag.SleepComment = "Bạn chưa ghi dữ liệu giấc ngủ đủ nhiều.";
            else if (sleepAvg < 6) ViewBag.SleepComment = "Bạn đang ngủ hơi ít, nên cố gắng tăng lên 7–8 giờ/ngày.";
            else if (sleepAvg <= 9) ViewBag.SleepComment = "Thời lượng ngủ của bạn đang ở mức khá tốt, hãy duy trì.";
            else ViewBag.SleepComment = "Bạn ngủ khá nhiều, hãy lắng nghe cơ thể và cân đối thời gian.";

            if (workoutAvg == 0) ViewBag.WorkoutComment = "Bạn hầu như chưa vận động, hãy bắt đầu từ 10–15 phút/ngày.";
            else if (workoutAvg < 30) ViewBag.WorkoutComment = "Mức vận động còn thấp, cố gắng đạt ≥ 30 phút/ngày.";
            else ViewBag.WorkoutComment = "Bạn vận động khá tốt, hãy duy trì thói quen này.";

            if (waterAvg == 0) ViewBag.WaterComment = "Bạn chưa ghi lại lượng nước uống, hãy tập theo dõi mỗi ngày.";
            else if (waterAvg < 1500) ViewBag.WaterComment = "Lượng nước hơi ít, nên đặt mục tiêu khoảng 1800–2200 ml/ngày.";
            else if (waterAvg <= 2500) ViewBag.WaterComment = "Lượng nước khá ổn, hãy tiếp tục duy trì.";
            else ViewBag.WaterComment = "Bạn uống khá nhiều nước, chú ý phân bổ đều trong ngày.";

            var labels = last7.Select(h => h.Date.ToString("dd/MM")).ToArray();
            var sleepSeries = last7.Select(h => h.SleepHours ?? 0).ToArray();
            var workoutSeries = last7.Select(h => h.WorkoutMinutes ?? 0).ToArray();
            var waterSeries = last7.Select(h => h.WaterMl ?? 0).ToArray();

            ViewBag.HabitChartLabels = JsonSerializer.Serialize(labels);
            ViewBag.SleepSeries = JsonSerializer.Serialize(sleepSeries);
            ViewBag.WorkoutSeries = JsonSerializer.Serialize(workoutSeries);
            ViewBag.WaterSeries = JsonSerializer.Serialize(waterSeries);

            return View("~/Views/Home/Habit.cshtml", vm);
        }

        // ===================== THÓI QUEN & ĂN UỐNG – POST =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveHabit(HabitViewModel model, decimal? WaterLit)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var entry = await _context.HabitEntries
                .FirstOrDefaultAsync(h => h.UserId == user.Id && h.Date == model.Date);

            if (entry == null)
            {
                entry = new HabitEntry
                {
                    UserId = user.Id,
                    Date = model.Date
                };
                _context.HabitEntries.Add(entry);
            }

            entry.SleepHours = model.SleepHours ?? 0;
            entry.WorkoutMinutes = model.WorkoutMinutes ?? 0;
            entry.WaterMl = WaterLit.HasValue ? (int)(WaterLit.Value * 1000) : 0;
            entry.DietNote = model.DietNote;
            entry.OtherNotes = model.OtherNotes;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã lưu thói quen hôm nay!";
            return RedirectToAction("Habit");
        }

        // ===================== PHÂN TÍCH THÓI QUEN – VIEW RIÊNG =====================
        [HttpGet]
        public async Task<IActionResult> Analysis()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var today = DateOnly.FromDateTime(DateTime.Today);
            var from7 = today.AddDays(-6);
            var from30 = today.AddDays(-29);

            var last7 = await _context.HabitEntries
                .Where(h => h.UserId == user.Id && h.Date >= from7 && h.Date <= today)
                .OrderBy(h => h.Date)
                .ToListAsync();

            var last30 = await _context.HabitEntries
                .Where(h => h.UserId == user.Id && h.Date >= from30 && h.Date <= today)
                .OrderBy(h => h.Date)
                .ToListAsync();

            var latestBmiRecord = await _context.BmiRecords
                .Where(b => b.UserId == user.Id)
                .OrderByDescending(b => b.CreatedAt)
                .FirstOrDefaultAsync();

            decimal? latestBmi = latestBmiRecord?.Bmi;
            string? bmiCategory = latestBmiRecord?.Category;

            var vm = HabitAnalysisService.BuildAnalysis(last7, last30, latestBmi, bmiCategory);

            // ====== FIX: Luôn đủ 7 ngày cho Chart ======
            var map7 = vm.Trend7.ToDictionary(x => x.Date, x => x.Score);

            var days7 = Enumerable.Range(0, 7)
                .Select(i => from7.AddDays(i))
                .ToList();

            var labels7 = days7.Select(d => d.ToString("dd/MM")).ToArray();
            var scores7 = days7.Select(d => map7.TryGetValue(d, out var s) ? s : 0).ToArray();

            ViewBag.Labels7 = JsonSerializer.Serialize(labels7);
            ViewBag.Scores7 = JsonSerializer.Serialize(scores7);

            return View("~/Views/Habit/Analysis.cshtml", vm);
        }

        // ===================== TƯ VẤN & GỢI Ý =====================
        [HttpGet]
        public async Task<IActionResult> Advice()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var latestBmiRecord = await _context.BmiRecords
                .Where(b => b.UserId == user.Id)
                .OrderByDescending(b => b.CreatedAt)
                .FirstOrDefaultAsync();

            string? bmiCategory = latestBmiRecord?.Category;
            decimal? latestBmi = latestBmiRecord?.Bmi;

            var mealQuery = _context.MealPlanTemplates.AsQueryable();
            var workoutQuery = _context.WorkoutTemplates.AsQueryable();

            if (!string.IsNullOrWhiteSpace(bmiCategory))
            {
                mealQuery = mealQuery.Where(m => m.BmiCategory == bmiCategory || m.BmiCategory == "Chung");
                workoutQuery = workoutQuery.Where(w => w.BmiCategory == bmiCategory || w.BmiCategory == "Chung");
            }

            var vm = new AdviceViewModel
            {
                LatestBmi = latestBmi,
                BmiCategory = bmiCategory,
                MealPlans = await mealQuery.ToListAsync(),
                Workouts = await workoutQuery.ToListAsync()
            };

            return View("~/Views/Home/Advice.cshtml", vm);
        }

        // ===================== BÀI BÁO LIÊN QUAN – LẤY TỪ RSS =====================
        private async Task<List<RelatedArticleViewModel>> FetchRelatedArticlesAsync(string? bmiCategory)
        {
            var rssFeeds = new (string Url, string Source)[]
            {
                ("https://vnexpress.net/rss/suc-khoe.rss", "VnExpress · Sức khỏe"),
                ("https://tuoitre.vn/rss/suc-khoe.rss",   "Tuổi Trẻ · Sức khỏe"),
                ("https://vietnamnet.vn/rss/suc-khoe.rss","VietNamNet · Sức khỏe"),
                ("https://www.healthline.com/rss",        "Healthline")
            };

            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(6);
            var results = new List<RelatedArticleViewModel>();

            string StripHtml(string? input)
            {
                if (string.IsNullOrWhiteSpace(input)) return "";
                return Regex.Replace(input, "<.*?>", string.Empty).Trim();
            }

            string? ExtractFirstImage(string? html)
            {
                if (string.IsNullOrWhiteSpace(html)) return null;
                var match = Regex.Match(
                    html,
                    "<img[^>]+src=[\"'](?<src>[^\"']+)[\"'][^>]*>",
                    RegexOptions.IgnoreCase
                );
                return match.Success ? match.Groups["src"].Value : null;
            }

            foreach (var feed in rssFeeds)
            {
                try
                {
                    var xml = await client.GetStringAsync(feed.Url);
                    var doc = XDocument.Parse(xml);
                    if (doc.Root == null) continue;

                    if (doc.Root.Name.LocalName.Equals("rss", StringComparison.OrdinalIgnoreCase))
                    {
                        var items = doc.Descendants("item").Take(10);
                        foreach (var item in items)
                        {
                            var title = WebUtility.HtmlDecode((string?)item.Element("title") ?? "");
                            var link = (string?)item.Element("link") ?? "";
                            var descriptionRaw = (string?)item.Element("description") ?? "";
                            var description = WebUtility.HtmlDecode(StripHtml(descriptionRaw));

                            var enclosure = item.Element("enclosure");
                            var imageUrl = (string?)enclosure?.Attribute("url")
                                           ?? ExtractFirstImage(descriptionRaw);

                            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(link))
                                continue;

                            results.Add(new RelatedArticleViewModel
                            {
                                Category = feed.Source,
                                Title = title,
                                Description = description,
                                Url = link,
                                ImageUrl = imageUrl
                            });
                        }
                    }
                    else if (doc.Root.Name.LocalName.Equals("feed", StringComparison.OrdinalIgnoreCase))
                    {
                        XNamespace ns = doc.Root.Name.Namespace;
                        XNamespace mediaNs = "http://search.yahoo.com/mrss/";

                        var entries = doc.Root.Elements(ns + "entry").Take(10);

                        foreach (var entry in entries)
                        {
                            var title = WebUtility.HtmlDecode((string?)entry.Element(ns + "title") ?? "");

                            var linkEl = entry.Elements(ns + "link")
                                              .FirstOrDefault(l => (string?)l.Attribute("rel") == "alternate")
                                       ?? entry.Element(ns + "link");
                            var link = (string?)linkEl?.Attribute("href") ?? "";

                            var summaryRaw = (string?)entry.Element(ns + "summary")
                                           ?? (string?)entry.Element(ns + "content")
                                           ?? "";
                            var description = WebUtility.HtmlDecode(StripHtml(summaryRaw));

                            var thumb = entry.Elements(mediaNs + "thumbnail").FirstOrDefault();
                            var mediaContent = entry.Elements(mediaNs + "content").FirstOrDefault();
                            var imageUrl = (string?)thumb?.Attribute("url")
                                           ?? (string?)mediaContent?.Attribute("url")
                                           ?? ExtractFirstImage(summaryRaw);

                            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(link))
                                continue;

                            results.Add(new RelatedArticleViewModel
                            {
                                Category = feed.Source,
                                Title = title,
                                Description = description,
                                Url = link,
                                ImageUrl = imageUrl
                            });
                        }
                    }
                }
                catch
                {
                    continue;
                }
            }

            if (!string.IsNullOrWhiteSpace(bmiCategory))
            {
                string keyword = bmiCategory switch
                {
                    "Thiếu cân" => "thiếu cân",
                    "Thừa cân" => "thừa cân",
                    "Béo phì" => "béo phì",
                    _ => "cân nặng"
                };

                var filtered = results.Where(a =>
                    a.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (a.Description ?? "").Contains(keyword, StringComparison.OrdinalIgnoreCase)
                ).ToList();

                if (filtered.Any())
                    results = filtered;
            }

            return results.Take(6).ToList();
        }

        // *** ApplyMealTemplate & ApplyWorkoutTemplate đã được gỡ bỏ ***
    }
}
