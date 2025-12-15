using System;

namespace PersonalHabits.Domain.Entities
{
    public class BmiRecord
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;   // FK tới AspNetUsers
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public decimal HeightCm { get; set; }               // Chiều cao (cm)
        public decimal WeightKg { get; set; }               // Cân nặng (kg)
        public decimal Bmi { get; set; }                    // Chỉ số BMI
        public string Category { get; set; } = string.Empty; // Phân loại (Thiếu cân, BT,...)
        public string Risk { get; set; } = string.Empty;     // Nguy cơ sức khỏe
    }
}
