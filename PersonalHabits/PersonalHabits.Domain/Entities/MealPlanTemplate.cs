namespace PersonalHabits.Domain.Entities
{
    public class MealPlanTemplate
    {
        public int Id { get; set; }

        // Tên thực đơn: "Tăng cân", "Giữ cân", "Giảm cân",...
        public string Name { get; set; } = string.Empty;

        // Mô tả ngắn
        public string Description { get; set; } = string.Empty;

        // Chi tiết bữa ăn (HTML hoặc text)
        public string Detail { get; set; } = string.Empty;

        // "Thiếu cân", "Bình thường", "Thừa cân", "Béo phì", hoặc "Chung"
        public string BmiCategory { get; set; } = string.Empty;
    }
}
