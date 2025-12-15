namespace PersonalHabits.Domain.Entities;

public class HealthRecord
{
    public int Id { get; set; }
    public string UserId { get; set; } = default!;
    public decimal HeightCm { get; set; }
    public decimal WeightKg { get; set; }
    public decimal BMI { get; set; }
    public int BMICategory { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}
