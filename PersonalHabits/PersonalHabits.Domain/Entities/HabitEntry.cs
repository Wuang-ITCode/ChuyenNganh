namespace PersonalHabits.Domain.Entities;

public class HabitEntry
{
    public int Id { get; set; }
    public string UserId { get; set; } = default!;
    public DateOnly Date { get; set; }
    public string? DietNote { get; set; }
    public decimal? SleepHours { get; set; }
    public int? WorkoutMinutes { get; set; }
    public int? WaterMl { get; set; }
    public string? OtherNotes { get; set; }
}
