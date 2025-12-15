using System;
using System.ComponentModel.DataAnnotations;

namespace PersonalHabits.Web.Models.Habits
{
    public class HabitViewModel
    {
        public int? Id { get; set; }

        [Display(Name = "Ngày")]
        public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Display(Name = "Giấc ngủ (giờ)")]
        [Range(0, 24, ErrorMessage = "Giấc ngủ phải từ 0–24 giờ")]
        public decimal? SleepHours { get; set; }

        [Display(Name = "Thời gian tập luyện (phút)")]
        [Range(0, 600, ErrorMessage = "Thời gian tập phải từ 0–600 phút")]
        public int? WorkoutMinutes { get; set; }

        [Display(Name = "Lượng nước (ml)")]
        [Range(0, 6000, ErrorMessage = "Nước uống phải từ 0–6000 ml")]
        public int? WaterMl { get; set; }

        [Display(Name = "Ghi chú ăn uống")]
        public string? DietNote { get; set; }

        [Display(Name = "Ghi chú khác")]
        public string? OtherNotes { get; set; }

        // ✅ Dùng để biết hôm đó đã có bản ghi hay chưa
        public bool HasEntry { get; set; }
    }
}
