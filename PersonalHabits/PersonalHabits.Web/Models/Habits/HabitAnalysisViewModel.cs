using System;
using System.Collections.Generic;

namespace PersonalHabits.Web.Models.Habits
{
    public class HabitTrendPoint
    {
        public DateOnly Date { get; set; }
        public int Score { get; set; }          // Điểm thói quen 0–100
    }

    public class HabitAnalysisViewModel
    {
        // ===== Thông tin BMI mới nhất =====
        public decimal? LatestBmi { get; set; }
        public string? BmiCategory { get; set; }

        // ===== Trung bình 7 ngày gần nhất =====
        public decimal AvgSleep7 { get; set; }
        public int AvgWorkout7 { get; set; }
        public int AvgWater7 { get; set; }

        // ===== Trung bình 30 ngày gần nhất =====
        public decimal AvgSleep30 { get; set; }
        public int AvgWorkout30 { get; set; }
        public int AvgWater30 { get; set; }

        // ===== Nhận xét chi tiết =====
        public string SleepComment { get; set; } = "";
        public string WorkoutComment { get; set; } = "";
        public string WaterComment { get; set; } = "";
        public string DietComment { get; set; } = "";    // ⬅️ MỚI THÊM
        public string OverallComment { get; set; } = "";

        // Danh sách gợi ý cụ thể
        public List<string> Recommendations { get; set; } = new();

        // ===== Dữ liệu cho biểu đồ =====
        public List<HabitTrendPoint> Trend7 { get; set; } = new();
        public List<HabitTrendPoint> Trend30 { get; set; } = new();
    }
}
