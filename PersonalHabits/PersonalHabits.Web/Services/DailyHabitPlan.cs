using PersonalHabits.Web.Models;
namespace PersonalHabits.Web.Services
{
    public class DailyHabitPlan
    {
        public string LevelName { get; set; } = "";
        public string Summary { get; set; } = "";
        public decimal SleepHours { get; set; }
        public int WorkoutMinutes { get; set; }
        public int WaterMl { get; set; }

        public string DietAdvice { get; set; } = "";
        public string WorkoutAdvice { get; set; } = "";
        public string ExtraNote { get; set; } = "";

        // 🔗 Video YouTube gợi ý bài tập
        public string? WorkoutVideoUrl { get; set; }
    }
}
