namespace PersonalHabits.Domain.Entities;

public class Goal
{
    public int Id { get; set; }
    public string UserId { get; set; } = default!;
    public decimal TargetBMI { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int Status { get; set; } = 0;
}
