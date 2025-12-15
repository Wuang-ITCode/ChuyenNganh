using PersonalHabits.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace PersonalHabits.Web.Services
{
    public interface IBmiInsightService
    {
        Task ApplyInsightAsync(string userId, decimal? currentBmi, PersonalHabits.Web.Models.BmiViewModel model);
    }

    public class BmiInsightService : IBmiInsightService
    {
        private readonly AppDbContext _context;
        public BmiInsightService(AppDbContext context) => _context = context;

        public async Task ApplyInsightAsync(string userId, decimal? currentBmi, PersonalHabits.Web.Models.BmiViewModel model)
        {
            if (model == null) return;

            // lấy 2 record mới nhất
            var last2 = await _context.BmiRecords
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .Take(2)
                .Select(x => x.Bmi)
                .ToListAsync();

            // Prev = record gần nhất trước current (nếu current vừa tính nhưng chưa lưu thì Prev = last2[0])
            decimal? prev = null;
            if (last2.Count >= 1) prev = last2[0];
            if (last2.Count >= 2 && currentBmi.HasValue && prev.HasValue && currentBmi.Value == prev.Value)
                prev = last2[1];

            model.PrevBmi = prev;

            if (!currentBmi.HasValue || !prev.HasValue)
            {
                model.TrendText = "Chưa đủ dữ liệu lịch sử để so sánh.";
                model.CompareTextHtml = "<div>Hãy đo BMI thêm vài lần để hệ thống so sánh xu hướng.</div>";
                return;
            }

            var delta = Math.Round(currentBmi.Value - prev.Value, 2);
            model.DeltaBmi = delta;

            string direction = delta switch
            {
                > 0.2m => "tăng",
                < -0.2m => "giảm",
                _ => "ổn định"
            };

            model.TrendText = $"BMI {direction} so với lần trước.";

            var badge = direction switch
            {
                "tăng" => "badge bg-warning text-dark",
                "giảm" => "badge bg-success",
                _ => "badge bg-secondary"
            };

            model.CompareTextHtml =
                $@"<div>
                      <div><span class='{badge}'>So sánh</span></div>
                      <div>Lần trước: <b>{prev:0.00}</b> → Lần này: <b>{currentBmi:0.00}</b></div>
                      <div>Chênh lệch: <b>{delta:+0.00;-0.00;0.00}</b></div>
                   </div>";
        }
    }
}
