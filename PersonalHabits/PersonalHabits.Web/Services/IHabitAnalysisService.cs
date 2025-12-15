using System.Threading.Tasks;
using PersonalHabits.Web.Models.Habits;

namespace PersonalHabits.Web.Services
{
    public interface IHabitAnalysisService
    {
        Task<HabitAnalysisViewModel> BuildAnalysisAsync(string userId);
    }
}
