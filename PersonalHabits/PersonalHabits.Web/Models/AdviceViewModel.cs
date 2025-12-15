using System.Collections.Generic;
using PersonalHabits.Domain.Entities;

namespace PersonalHabits.Web.Models
{
    public class AdviceViewModel
    {
        public decimal? LatestBmi { get; set; }
        public string? BmiCategory { get; set; }

        public List<MealPlanTemplate> MealPlans { get; set; } = new();
        public List<WorkoutTemplate> Workouts { get; set; } = new();
    }
}
