using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using PersonalHabits.Web.Services;

namespace PersonalHabits.Web.Models
{
    public class BmiViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập chiều cao")]
        [Range(50, 250, ErrorMessage = "Chiều cao phải từ 50–250 cm")]
        public decimal? HeightCm { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập cân nặng")]
        [Range(20, 300, ErrorMessage = "Cân nặng phải từ 20–300 kg")]
        public decimal? WeightKg { get; set; }

        public decimal? Bmi { get; set; }
        public string? Category { get; set; }
        public string? Risk { get; set; }

        /// <summary>
        /// Đoạn mô tả “Điều này có ý nghĩa gì với bạn?” theo BMI.
        /// </summary>
        public string? MeaningText { get; set; }

        /// <summary>
        /// Danh sách gợi ý thay đổi lối sống tổng quát theo BMI.
        /// </summary>
        public List<string> LifestyleTips { get; set; } = new();

        public DailyHabitPlan? HabitPlan { get; set; }

        public string? DietAdvice { get; set; }      // Chế độ ăn uống
        public string? WorkoutAdvice { get; set; }   // Chế độ luyện tập

        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;

        public List<BmiHistoryItem> History { get; set; } = new();
        public string BmiGroupKey { get; set; } = "unknown"; // under/normal/over/obese/unknown
        public decimal? PrevBmi { get; set; }
        public decimal? DeltaBmi { get; set; }     // lần này - lần trước
        public string? TrendText { get; set; }     // mô tả: tăng/giảm/ổn định
        public string? CompareTextHtml { get; set; } // đoạn HTML ngắn hiển thị

        // Nội dung cho accordion Mẹo & lời khuyên
        public string? HeartTip { get; set; }
        public string? NutritionTip { get; set; }
        public string? MentalTip { get; set; }
        public string? ActivityTip { get; set; }
        public string? SleepTip { get; set; }
    }
}
