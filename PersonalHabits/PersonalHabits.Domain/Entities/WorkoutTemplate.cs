namespace PersonalHabits.Domain.Entities
{
    public class WorkoutTemplate
    {
        public int Id { get; set; }

        // Tên bài tập hoặc gói bài tập
        public string Name { get; set; } = string.Empty;

        // Mô tả ngắn
        public string Description { get; set; } = string.Empty;

        // Chi tiết bài tập (HTML hoặc text)
        public string Detail { get; set; } = string.Empty;

        // "Thiếu cân", "Bình thường", "Thừa cân", "Béo phì", hoặc "Chung"
        public string BmiCategory { get; set; } = string.Empty;
    }
}
