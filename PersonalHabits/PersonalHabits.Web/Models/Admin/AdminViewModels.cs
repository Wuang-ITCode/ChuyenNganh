using System;
using System.Collections.Generic;
using PersonalHabits.Domain.Entities;

namespace PersonalHabits.Web.Models.Admin
{
    // ==================== USERS ====================
    public class AdminUserListItemVm
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Roles { get; set; } = string.Empty;
    }

    public class AdminUserDetailVm
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Roles { get; set; } = string.Empty;

        public UserProfile? Profile { get; set; }
        public int BmiCount { get; set; }
        public int HabitCount { get; set; }
    }

    // ==================== PROFILES ====================

    public class AdminProfileVm
    {
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string Roles { get; set; } = "";
    }

    public class AdminProfileListItemVm
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
    }

    public class AdminProfileDetailVm
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }

        public string Occupation { get; set; } = string.Empty;
        public decimal DefaultHeightCm { get; set; }
        public decimal DefaultWeightKg { get; set; }
    }

    // ==================== BMI LIST ====================
    public class AdminBmiListItemVm
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public decimal HeightCm { get; set; }
        public decimal WeightKg { get; set; }
        public decimal Bmi { get; set; }
        public string Category { get; set; } = string.Empty;
    }

    // ==================== BMI DETAIL (KÈM KẾ HOẠCH) ====================
    public class AdminBmiDetailVm
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public decimal HeightCm { get; set; }
        public decimal WeightKg { get; set; }
        public decimal Bmi { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Risk { get; set; } = string.Empty;

        // Kế hoạch gợi ý
        public string LevelName { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public decimal SleepHours { get; set; }
        public int WorkoutMinutes { get; set; }
        public int WaterMl { get; set; }

        public string DietAdvice { get; set; } = string.Empty;
        public string WorkoutAdvice { get; set; } = string.Empty;
        public string ExtraNote { get; set; } = string.Empty;

        public string WorkoutVideoUrl { get; set; } = string.Empty;
    }

    // ==================== HABIT ENTRIES LIST ====================
    public class AdminHabitEntryListItemVm
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;

        public DateOnly Date { get; set; }

        // !!! để nullable cho đúng entity và dùng được ?. trong view
        public decimal? SleepHours { get; set; }
        public int? WorkoutMinutes { get; set; }
        public int? WaterMl { get; set; }
    }

    // ==================== HABIT DETAIL ====================
    public class AdminHabitDetailVm
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;

        public DateOnly Date { get; set; }

        public string? DietNote { get; set; }

        // nullable giống entity
        public decimal? SleepHours { get; set; }
        public int? WorkoutMinutes { get; set; }
        public int? WaterMl { get; set; }

        public string? OtherNotes { get; set; }
    }
}
