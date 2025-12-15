using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalHabits.Domain.Entities;
using PersonalHabits.Infrastructure.Data;
using PersonalHabits.Web.Models.Habits;
using PersonalHabits.Web.Services;

namespace PersonalHabits.Web.Controllers
{
    [Authorize]
    public class HabitController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public HabitController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // =================== INDEX – xem & nhập thói quen hôm nay ===================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var today = DateOnly.FromDateTime(DateTime.Today);

            var entry = await _context.HabitEntries
                .FirstOrDefaultAsync(x => x.UserId == user.Id && x.Date == today);

            var vm = new HabitViewModel
            {
                Date = today,
                SleepHours = entry?.SleepHours,
                WorkoutMinutes = entry?.WorkoutMinutes,
                WaterMl = entry?.WaterMl,
                DietNote = entry?.DietNote,
                OtherNotes = entry?.OtherNotes,
                HasEntry = entry != null
            };

            return View("~/Views/Habit/Index.cshtml",vm); // Views/Habit/Index.cshtml
        }

        // =================== UPDATE – chỉnh sửa / lưu thói quen hôm nay ===================
        [HttpGet]
        public async Task<IActionResult> Update()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var today = DateOnly.FromDateTime(DateTime.Today);

            var entry = await _context.HabitEntries
                .FirstOrDefaultAsync(x => x.UserId == user.Id && x.Date == today);

            var vm = new HabitViewModel
            {
                Date = today,
                SleepHours = entry?.SleepHours,
                WorkoutMinutes = entry?.WorkoutMinutes,
                WaterMl = entry?.WaterMl,
                DietNote = entry?.DietNote,
                OtherNotes = entry?.OtherNotes,
                HasEntry = entry != null
            };

            return View("~/Views/Habit/Update.cshtml",vm); // Views/Habit/Update.cshtml (nếu bạn dùng riêng)
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(HabitViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var today = DateOnly.FromDateTime(DateTime.Today);

            var entry = await _context.HabitEntries
                .FirstOrDefaultAsync(x => x.UserId == user.Id && x.Date == today);

            // ===== NƯỚC UỐNG: nhận theo LÍT (input name="WaterLit") rồi convert sang ml =====
            decimal? waterMl = model.WaterMl; // fallback nếu không có WaterLit

            if (Request.Form.TryGetValue("WaterLit", out var waterLitValues) &&
                decimal.TryParse(
                    waterLitValues.ToString().Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var waterLit))
            {
                // Lưu dưới dạng ml trong DB
                waterMl = waterLit * 1000m;
            }

            // Convert decimal? -> int ml để lưu
            int waterInt = waterMl.HasValue ? (int)Math.Round(waterMl.Value) : 0;

            if (entry == null)
            {
                entry = new HabitEntry
                {
                    UserId = user.Id,
                    Date = today,
                    SleepHours = model.SleepHours,
                    WorkoutMinutes = model.WorkoutMinutes,
                    WaterMl = waterInt,
                    DietNote = model.DietNote,
                    OtherNotes = model.OtherNotes
                };

                _context.HabitEntries.Add(entry);
            }
            else
            {
                entry.SleepHours = model.SleepHours;
                entry.WorkoutMinutes = model.WorkoutMinutes;
                entry.WaterMl = waterInt;
                entry.DietNote = model.DietNote;
                entry.OtherNotes = model.OtherNotes;

                _context.HabitEntries.Update(entry);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thói quen hôm nay thành công!";
            return RedirectToAction(nameof(Index));
        }

        // =================== ANALYSIS – trang phân tích chi tiết ===================
        [HttpGet]
        public async Task<IActionResult> Analysis()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var today = DateOnly.FromDateTime(DateTime.Today);
            var from7 = today.AddDays(-6);     // 7 ngày (tính cả hôm nay)
            var from30 = today.AddDays(-29);   // 30 ngày

            var last7 = await _context.HabitEntries
                .Where(h => h.UserId == user.Id && h.Date >= from7 && h.Date <= today)
                .OrderBy(h => h.Date)
                .ToListAsync();

            var last30 = await _context.HabitEntries
                .Where(h => h.UserId == user.Id && h.Date >= from30 && h.Date <= today)
                .OrderBy(h => h.Date)
                .ToListAsync();

            // BMI mới nhất (nếu có)
            var latestBmiRecord = await _context.BmiRecords
                .Where(b => b.UserId == user.Id)
                .OrderByDescending(b => b.CreatedAt)
                .FirstOrDefaultAsync();

            decimal? latestBmi = latestBmiRecord?.Bmi;
            string? bmiCategory = latestBmiRecord?.Category;

            // Gọi service phân tích (tĩnh) để ra HabitAnalysisViewModel
            var vm = HabitAnalysisService.BuildAnalysis(last7, last30, latestBmi, bmiCategory);

            // Dữ liệu cho Chart.js 7 ngày
            var labels7 = vm.Trend7.Select(t => t.Date.ToString("dd/MM")).ToArray();
            var scores7 = vm.Trend7.Select(t => t.Score).ToArray();

            ViewBag.Labels7 = System.Text.Json.JsonSerializer.Serialize(labels7);
            ViewBag.Scores7 = System.Text.Json.JsonSerializer.Serialize(scores7);

            // Nếu sau này cần 30 ngày:
            var labels30 = vm.Trend30.Select(t => t.Date.ToString("dd/MM")).ToArray();
            var scores30 = vm.Trend30.Select(t => t.Score).ToArray();

            ViewBag.Labels30 = System.Text.Json.JsonSerializer.Serialize(labels30);
            ViewBag.Scores30 = System.Text.Json.JsonSerializer.Serialize(scores30);

            return View("~/Views/Habit/Analysis.cshtml",vm); // Views/Habit/Analysis.cshtml
        }
    }
}
