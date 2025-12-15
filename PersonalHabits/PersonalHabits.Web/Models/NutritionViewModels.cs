using System.Collections.Generic;

namespace PersonalHabits.Web.Models
{
    /// <summary>
    /// ViewModel cho từng món ăn dinh dưỡng
    /// </summary>
    public class NutritionDishViewModel
    {
        public string Name { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public string Serving { get; set; } = string.Empty;

        public string Difficulty { get; set; } = string.Empty;

        public string Time { get; set; } = string.Empty;

        // (Tùy chọn – dùng cho "Món ngon gợi ý")
        public bool IsRecommended { get; set; } = false;

        // (Tùy chọn – dùng cho "Món bạn yêu thích")
        public bool IsFavorite { get; set; } = false;
        public string VideoUrl { get; set; } = "";
        public string? DetailController { get; set; }
        public string? DetailAction { get; set; }
    }

    /// <summary>
    /// ViewModel cho 1 nhóm thực đơn (ví dụ: Bổ Máu, BMI Thấp, BMI Cao...)
    /// </summary>
    public class NutritionCategoryViewModel
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public decimal? LatestBmi { get; set; }
        public string? BmiCategory { get; set; }   // "Bình thường", "Thừa cân", ...
        public string BmiGroupKey { get; set; } = "unknown"; // under/normal/over/obese/unknown

        public IList<NutritionDishViewModel> Dishes { get; set; }
            = new List<NutritionDishViewModel>();
    }
}
