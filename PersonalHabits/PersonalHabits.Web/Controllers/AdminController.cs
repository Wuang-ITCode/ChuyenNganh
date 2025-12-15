using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalHabits.Infrastructure.Data;
using PersonalHabits.Web.Models.Admin;
using PersonalHabits.Web.Services;

namespace PersonalHabits.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            AppDbContext context,
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // ===================== DASHBOARD =====================
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.UserCount = await _userManager.Users.CountAsync();
            ViewBag.ProfileCount = await _context.UserProfiles.CountAsync();

            // BMI: tổng DB
            ViewBag.BmiCountAll = await _context.BmiRecords.CountAsync();

            // BMI: đồng bộ trang /Admin/Bmi (join được user)
            ViewBag.BmiCountValid = await (
                from b in _context.BmiRecords
                join u in _userManager.Users on b.UserId equals u.Id
                select b.Id
            ).CountAsync();

            // Habit: tổng DB
            ViewBag.HabitEntriesAll = await _context.HabitEntries.CountAsync();

            // Habit: đồng bộ trang /Admin/HabitEntries (join được user)
            ViewBag.HabitEntriesValid = await (
                from h in _context.HabitEntries
                join u in _userManager.Users on h.UserId equals u.Id
                select h.Id
            ).CountAsync();

            // 👉 để Dashboard view cũ của bạn vẫn hiện số, map thêm key cũ:
            ViewBag.BmiCount = ViewBag.BmiCountValid;
            ViewBag.HabitEntries = ViewBag.HabitEntriesValid;

            return View();
        }

        // ===================== USERS LIST =====================
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.UserName)
                .ToListAsync();

            var result = new List<AdminUserListItemVm>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);

                result.Add(new AdminUserListItemVm
                {
                    Id = u.Id,
                    UserName = u.UserName ?? string.Empty,
                    Email = u.Email ?? string.Empty,
                    Roles = roles.Any() ? string.Join(", ", roles) : "User"
                });
            }

            return View(result);
        }

        // ===================== USER DETAIL =====================
        public async Task<IActionResult> UserDetail(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            var bmiCount = await _context.BmiRecords.CountAsync(b => b.UserId == user.Id);
            var habitCount = await _context.HabitEntries.CountAsync(h => h.UserId == user.Id);

            var vm = new AdminUserDetailVm
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Roles = roles.Any() ? string.Join(", ", roles) : "User",
                Profile = profile,
                BmiCount = bmiCount,
                HabitCount = habitCount
            };

            return View(vm);
        }

        // ===================== ADMIN PROFILE (THÔNG TIN CÁ NHÂN ADMIN) =====================
        [HttpGet]
        public async Task<IActionResult> AdminProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var roles = await _userManager.GetRolesAsync(user);

            var vm = new AdminProfileVm
            {
                UserName = user.UserName ?? "",
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber ?? "",
                Roles = roles.Any() ? string.Join(", ", roles) : "Admin"
            };

            // View: Views/Admin/AdminProfile.cshtml
            return View(vm);
        }

        // ===================== PROFILES LIST (DANH SÁCH HỒ SƠ USER) =====================
        public async Task<IActionResult> Profiles()
        {
            var profiles =
                from p in _context.UserProfiles
                join u in _userManager.Users on p.UserId equals u.Id
                orderby p.FullName
                select new AdminProfileListItemVm
                {
                    UserId = p.UserId,
                    FullName = p.FullName,
                    Email = p.Email,
                    Gender = p.Gender,
                    BirthDate = p.BirthDate
                };

            return View(await profiles.ToListAsync());
        }

        // ===================== PROFILE DETAIL =====================
        public async Task<IActionResult> ProfileDetail(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == id);
            if (profile == null)
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);

            var vm = new AdminProfileDetailVm
            {
                UserId = id,
                UserName = user?.UserName ?? string.Empty,
                Email = profile.Email,
                FullName = profile.FullName,
                Gender = profile.Gender,
                BirthDate = profile.BirthDate,
                Occupation = profile.Occupation,
                DefaultHeightCm = profile.DefaultHeightCm,
                DefaultWeightKg = profile.DefaultWeightKg
            };

            return View(vm);
        }

        // ===================== BMI RECORDS (LIST) =====================
        public async Task<IActionResult> Bmi()
        {
            // số record hợp lệ (join user)
            ViewBag.BmiCountValid = await (
                from b in _context.BmiRecords
                join u in _userManager.Users on b.UserId equals u.Id
                select b.Id
            ).CountAsync();

            // tổng DB
            ViewBag.BmiCountAll = await _context.BmiRecords.CountAsync();

            var query =
                from b in _context.BmiRecords
                join u in _userManager.Users on b.UserId equals u.Id
                orderby b.CreatedAt descending
                select new AdminBmiListItemVm
                {
                    Id = b.Id,
                    UserId = b.UserId,
                    UserName = u.UserName!,
                    CreatedAt = b.CreatedAt,
                    HeightCm = b.HeightCm,
                    WeightKg = b.WeightKg,
                    Bmi = b.Bmi,
                    Category = b.Category
                };

            var list = await query.ToListAsync();
            return View(list);
        }

        // ===================== BMI DETAIL (PLAN + YOUTUBE) =====================
        public async Task<IActionResult> BmiDetail(int id)
        {
            var record = await _context.BmiRecords.FirstOrDefaultAsync(b => b.Id == id);
            if (record == null)
                return NotFound();

            var user = await _userManager.FindByIdAsync(record.UserId);
            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == record.UserId);

            var gender = profile?.Gender;

            var plan = BmiAdviceService.BuildDailyPlan(record.Bmi, gender);
            var workoutVideoUrl = GetWorkoutVideoUrl(record.Bmi, gender);

            var vm = new AdminBmiDetailVm
            {
                Id = record.Id,
                UserId = record.UserId,
                UserName = user?.UserName ?? string.Empty,
                CreatedAt = record.CreatedAt,
                HeightCm = record.HeightCm,
                WeightKg = record.WeightKg,
                Bmi = record.Bmi,
                Category = record.Category,
                Risk = record.Risk,

                LevelName = plan.LevelName,
                Summary = plan.Summary,
                SleepHours = plan.SleepHours,
                WorkoutMinutes = plan.WorkoutMinutes,
                WaterMl = plan.WaterMl,
                DietAdvice = plan.DietAdvice,
                WorkoutAdvice = plan.WorkoutAdvice,
                ExtraNote = plan.ExtraNote,
                WorkoutVideoUrl = workoutVideoUrl
            };

            return View(vm);
        }

        // ===================== HABIT ENTRIES (LIST) =====================
        public async Task<IActionResult> HabitEntries()
        {
            ViewBag.TotalHabitCountAll = await _context.HabitEntries.CountAsync();

            ViewBag.TotalHabitCountValid = await (
                from h in _context.HabitEntries
                join u in _userManager.Users on h.UserId equals u.Id
                select h.Id
            ).CountAsync();

            // để view cũ của bạn vẫn dùng @ViewBag.TotalHabitCount
            ViewBag.TotalHabitCount = ViewBag.TotalHabitCountValid;

            var query =
                from h in _context.HabitEntries
                join u in _userManager.Users on h.UserId equals u.Id
                orderby h.Date descending
                select new AdminHabitEntryListItemVm
                {
                    Id = h.Id,
                    UserId = h.UserId,
                    UserName = u.UserName!,
                    Date = h.Date,
                    SleepHours = h.SleepHours,
                    WorkoutMinutes = h.WorkoutMinutes,
                    WaterMl = h.WaterMl
                };

            var list = await query.ToListAsync();
            return View(list);
        }

        // ===================== HABIT DETAIL =====================
        public async Task<IActionResult> HabitDetail(int id)
        {
            var entry = await _context.HabitEntries.FirstOrDefaultAsync(h => h.Id == id);
            if (entry == null)
                return NotFound();

            var user = await _userManager.FindByIdAsync(entry.UserId);

            var vm = new AdminHabitDetailVm
            {
                Id = entry.Id,
                UserId = entry.UserId,
                UserName = user?.UserName ?? string.Empty,
                Date = entry.Date,
                DietNote = entry.DietNote,
                SleepHours = entry.SleepHours,
                WorkoutMinutes = entry.WorkoutMinutes,
                WaterMl = entry.WaterMl,
                OtherNotes = entry.OtherNotes
            };

            return View(vm);
        }

        // ===================== HELPER: CHỌN VIDEO YOUTUBE =====================
        private string GetWorkoutVideoUrl(decimal bmi, string? gender)
        {
            var g = (gender ?? string.Empty).Trim().ToLower();

            if (bmi < 18.5m)
            {
                if (g.Contains("nữ") || g.Contains("female"))
                    return "https://www.youtube.com/watch?v=L1cF4lJ7G8A";
                return "https://www.youtube.com/watch?v=U0bhE67HuDY";
            }

            if (bmi < 25m)
            {
                if (g.Contains("nữ") || g.Contains("female"))
                    return "https://www.youtube.com/watch?v=UBMk30rjy0o";
                return "https://www.youtube.com/watch?v=ml6cT4AZdqI";
            }

            if (bmi < 30m)
            {
                if (g.Contains("nữ") || g.Contains("female"))
                    return "https://www.youtube.com/watch?v=IT94xC35u6k";
                return "https://www.youtube.com/watch?v=fcN37TxBE_s";
            }

            if (g.Contains("nữ") || g.Contains("female"))
                return "https://www.youtube.com/watch?v=eEnW7c8bBEU";

            return "https://www.youtube.com/watch?v=QFq5jdwWwX4";
        }
    }
}
