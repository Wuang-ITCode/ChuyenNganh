using System;
using System.Collections.Generic;
using System.Linq;
using PersonalHabits.Domain.Entities;
using PersonalHabits.Web.Models.Habits;

namespace PersonalHabits.Web.Services
{
    public static class HabitAnalysisService
    {
        // Chuẩn "khoa học" đơn giản (có thể tweak thêm)
        private const decimal TargetSleepMin = 7.0m;
        private const decimal TargetSleepMax = 9.0m;
        private const int TargetWorkoutPerDay = 30;    // phút
        private const int TargetWaterMl = 2000;        // ml / ngày

        /// <summary>
        /// Tính điểm cho 1 ngày (0–100) dựa vào thói quen + BMI
        /// </summary>
        public static int ComputeDailyScore(HabitEntry e, decimal? bmi)
        {
            if (e == null) return 0;

            var score = 0;

            // ===== Ngủ (tối đa 40 điểm) =====
            if (e.SleepHours.HasValue)
            {
                var s = e.SleepHours.Value;
                if (s >= TargetSleepMin && s <= TargetSleepMax)
                    score += 40;
                else if (s >= 6 && s <= 10)
                    score += 25;
                else
                    score += 10;
            }

            // ===== Tập luyện (tối đa 35 điểm) =====
            if (e.WorkoutMinutes.HasValue)
            {
                var w = e.WorkoutMinutes.Value;
                if (w >= TargetWorkoutPerDay)
                    score += 35;
                else if (w >= 15)
                    score += 20;
                else if (w > 0)
                    score += 10;
            }

            // ===== Nước uống (tối đa 25 điểm) =====
            if (e.WaterMl.HasValue)
            {
                var w = e.WaterMl.Value;
                if (w >= TargetWaterMl)
                    score += 25;
                else if (w >= 1500)
                    score += 15;
                else if (w >= 1000)
                    score += 8;
            }

            // Nếu BMI cao (thừa cân, béo phì) mà không tập nhiều → trừ nhẹ
            if (bmi.HasValue && bmi.Value >= 25m)
            {
                if (!e.WorkoutMinutes.HasValue || e.WorkoutMinutes.Value < 20)
                    score -= 10;
            }

            if (score < 0) score = 0;
            if (score > 100) score = 100;
            return score;
        }

        public static HabitAnalysisViewModel BuildAnalysis(
            IEnumerable<HabitEntry> last7,
            IEnumerable<HabitEntry> last30,
            decimal? latestBmi,
            string? bmiCategory)
        {
            var vm = new HabitAnalysisViewModel
            {
                LatestBmi = latestBmi,
                BmiCategory = bmiCategory
            };

            // Chuyển sang list để dùng nhiều lần
            var list7 = last7.ToList();
            var list30 = last30.ToList();

            // ===== Trung bình 7 ngày =====
            if (list7.Any())
            {
                vm.AvgSleep7 = (decimal)list7.Where(x => x.SleepHours.HasValue)
                    .DefaultIfEmpty()
                    .Average(x => x?.SleepHours ?? 0);

                vm.AvgWorkout7 = (int)list7.Where(x => x.WorkoutMinutes.HasValue)
                    .DefaultIfEmpty()
                    .Average(x => x?.WorkoutMinutes ?? 0);

                vm.AvgWater7 = (int)list7.Where(x => x.WaterMl.HasValue)
                    .DefaultIfEmpty()
                    .Average(x => x?.WaterMl ?? 0);
            }

            // ===== Trung bình 30 ngày =====
            if (list30.Any())
            {
                vm.AvgSleep30 = (decimal)list30.Where(x => x.SleepHours.HasValue)
                    .DefaultIfEmpty()
                    .Average(x => x?.SleepHours ?? 0);

                vm.AvgWorkout30 = (int)list30.Where(x => x.WorkoutMinutes.HasValue)
                    .DefaultIfEmpty()
                    .Average(x => x?.WorkoutMinutes ?? 0);

                vm.AvgWater30 = (int)list30.Where(x => x.WaterMl.HasValue)
                    .DefaultIfEmpty()
                    .Average(x => x?.WaterMl ?? 0);
            }

            // ===== Nhận xét theo chuẩn =====
            vm.SleepComment = BuildSleepComment(vm.AvgSleep7);
            vm.WorkoutComment = BuildWorkoutComment(vm.AvgWorkout7, latestBmi);
            vm.WaterComment = BuildWaterComment(vm.AvgWater7);

            // ===== Nhận xét về ăn uống (DietNote) =====
            vm.DietComment = BuildDietComment(list7);

            // Overall
            vm.OverallComment =
                "Nhìn tổng thể, thói quen của bạn " +
                EvaluateOverall(vm.AvgSleep7, vm.AvgWorkout7, vm.AvgWater7, latestBmi);

            // ===== Gợi ý chi tiết (có xét DietNote) =====
            vm.Recommendations = BuildRecommendations(vm, latestBmi, list7);

            // ===== Điểm & biểu đồ =====
            foreach (var e in list7.OrderBy(x => x.Date))
            {
                vm.Trend7.Add(new HabitTrendPoint
                {
                    Date = e.Date,
                    Score = ComputeDailyScore(e, latestBmi)
                });
            }

            foreach (var e in list30.OrderBy(x => x.Date))
            {
                vm.Trend30.Add(new HabitTrendPoint
                {
                    Date = e.Date,
                    Score = ComputeDailyScore(e, latestBmi)
                });
            }

            return vm;
        }

        // ---------- Helpers nhận xét / gợi ý ----------

        private static string BuildSleepComment(decimal avgSleep)
        {
            if (avgSleep == 0) return "Bạn chưa ghi lại dữ liệu giấc ngủ gần đây.";
            if (avgSleep < 6) return "Bạn đang ngủ khá ít so với khuyến nghị (7–9h). Nên cố gắng ngủ sớm và đủ giấc hơn.";
            if (avgSleep > 9.5m) return "Bạn có xu hướng ngủ nhiều hơn mức khuyến nghị. Hãy xem lại lịch sinh hoạt để tránh mệt mỏi/uể oải.";
            if (avgSleep >= 7 && avgSleep <= 9) return "Thời lượng ngủ của bạn đang ở mức rất tốt (7–9h). Hãy cố gắng duy trì.";
            return "Giấc ngủ tương đối ổn, nhưng có thể tối ưu hơn nếu duy trì ổn định quanh 7–9h.";
        }

        private static string BuildWorkoutComment(int avgWorkout, decimal? bmi)
        {
            if (avgWorkout == 0) return "Bạn chưa có hoạt động luyện tập được ghi nhận. Nên bắt đầu với 10–15 phút đi bộ mỗi ngày.";

            string bmiNote = "";
            if (bmi.HasValue && bmi.Value >= 25m)
                bmiNote = " (vì BMI hiện tại hơi cao, nên ưu tiên đi bộ nhanh/cardio nhẹ thường xuyên hơn).";

            if (avgWorkout >= 30) return "Thời gian vận động trung bình mỗi ngày khá tốt (≥ 30 phút). Hãy kết hợp thêm giãn cơ và luyện tập toàn thân" + bmiNote;
            if (avgWorkout >= 15) return "Bạn có vận động nhưng chưa đạt 30 phút/ngày. Cố gắng tăng dần thêm 5–10 phút mỗi ngày" + bmiNote;
            return "Thời gian tập luyện còn khá ít. Bắt đầu với những bài tập nhẹ 10–15 phút và tăng dần lên 30 phút/ngày" + bmiNote;
        }

        private static string BuildWaterComment(int avgWater)
        {
            if (avgWater == 0) return "Chưa có dữ liệu về lượng nước uống. Nên đặt mục tiêu uống nước đều trong ngày (ít nhất 6–8 ly).";
            if (avgWater >= 2000) return "Lượng nước trung bình của bạn khá tốt (khoảng ≥ 2 lít/ngày). Hãy duy trì.";
            if (avgWater >= 1500) return "Lượng nước của bạn tạm ổn nhưng vẫn có thể tăng thêm một chút để đạt ≥ 2 lít/ngày.";
            return "Bạn uống nước hơi ít so với khuyến nghị. Hãy thử mang theo chai nước và nhắc mình uống đều trong ngày.";
        }

        private static string BuildDietComment(IEnumerable<HabitEntry> entries)
        {
            var notes = entries
                .Where(e => !string.IsNullOrWhiteSpace(e.DietNote))
                .Select(e => e.DietNote!.ToLower())
                .ToList();

            if (!notes.Any())
                return "Bạn chưa ghi chép nhiều về chế độ ăn uống. Hãy thử ghi lại các bữa chính, đồ ngọt, đồ chiên và lượng rau mỗi ngày nhé.";

            int healthy = 0;
            int unhealthy = 0;

            foreach (var n in notes)
            {
                // từ khoá tốt
                if (n.Contains("rau") || n.Contains("trái cây") || n.Contains("trai cay") ||
                    n.Contains("salad") || n.Contains("gạo lứt") || n.Contains("gao lut") ||
                    n.Contains("ức gà") || n.Contains("uc ga") || n.Contains("cá") ||
                    n.Contains("ca hoi") || n.Contains("đậu") || n.Contains("dau nành") ||
                    n.Contains("hạt") || n.Contains("yến mạch"))
                {
                    healthy++;
                }

                // từ khoá chưa tốt
                if (n.Contains("trà sữa") || n.Contains("tra sua") ||
                    n.Contains("nước ngọt") || n.Contains("nuoc ngot") ||
                    n.Contains("đồ chiên") || n.Contains("do chien") ||
                    n.Contains("chiên rán") || n.Contains("ran") ||
                    n.Contains("fast food") || n.Contains("đồ ăn nhanh") ||
                    n.Contains("banh ngot") || n.Contains("bánh ngọt") ||
                    n.Contains("xúc xích") || n.Contains("xuc xich") ||
                    n.Contains("bia") || n.Contains("rượu"))
                {
                    unhealthy++;
                }
            }

            if (healthy == 0 && unhealthy == 0)
                return "Chế độ ăn uống của bạn chưa được ghi đủ chi tiết (ít từ khoá nhận diện). Bạn có thể ghi rõ hơn: đồ chiên, nước ngọt, rau, trái cây...";

            if (healthy > unhealthy && healthy >= 3)
                return "Nhật ký cho thấy bạn có xu hướng ăn khá lành mạnh (nhiều rau, trái cây hoặc thực phẩm tốt). Hãy cố gắng duy trì và hạn chế đồ chiên/nước ngọt.";

            if (unhealthy > healthy && unhealthy >= 3)
                return "Bạn đang sử dụng khá nhiều đồ chiên, nước ngọt hoặc thức ăn nhanh. Nên giảm dần tần suất và thay thế bằng rau, trái cây, đạm nạc để bảo vệ sức khỏe.";

            return "Chế độ ăn của bạn tương đối cân bằng, nhưng vẫn có một số ngày dùng đồ ngọt/đồ chiên. Hạn chế dần những ngày đó sẽ giúp cơ thể khỏe hơn.";
        }

        private static string EvaluateOverall(decimal avgSleep, int avgWorkout, int avgWater, decimal? bmi)
        {
            int ok = 0;
            if (avgSleep >= 7 && avgSleep <= 9) ok++;
            if (avgWorkout >= 30) ok++;
            if (avgWater >= 2000) ok++;

            if (ok == 3) return "đang rất cân bằng và lành mạnh. Tuyệt vời, hãy tiếp tục duy trì!";
            if (ok == 2) return "khá tốt nhưng vẫn còn một vài điểm cần tối ưu thêm.";
            if (ok == 1) return "cần được cải thiện thêm ở nhiều mặt (giấc ngủ, tập luyện hoặc uống nước).";
            return "còn khá xa so với chuẩn lành mạnh. Hãy bắt đầu cải thiện từng bước nhỏ mỗi ngày.";
        }

        private static List<string> BuildRecommendations(
            HabitAnalysisViewModel vm,
            decimal? bmi,
            IEnumerable<HabitEntry> last7)
        {
            var list = new List<string>();

            // Giấc ngủ
            if (vm.AvgSleep7 < 7 && vm.AvgSleep7 > 0)
                list.Add("Đặt giờ ngủ cố định trước 23h, tránh dùng điện thoại 30 phút trước khi ngủ để tăng chất lượng giấc ngủ.");
            else if (vm.AvgSleep7 > 9.5m)
                list.Add("Thử đặt báo thức sớm hơn 15–30 phút và tăng hoạt động ban ngày để giảm cảm giác uể oải.");

            // Tập luyện
            if (vm.AvgWorkout7 < 30)
            {
                if (bmi.HasValue && bmi.Value >= 25m)
                    list.Add("Bổ sung ít nhất 20–30 phút đi bộ nhanh mỗi ngày để hỗ trợ giảm mỡ và cải thiện BMI.");
                else
                    list.Add("Thêm 10–15 phút vận động vào buổi sáng hoặc chiều (đi bộ, giãn cơ, tập toàn thân nhẹ).");
            }

            // Nước uống
            if (vm.AvgWater7 < 2000 && vm.AvgWater7 > 0)
                list.Add("Chuẩn bị một chai nước 1 lít và đặt mục tiêu uống hết 2 chai trong ngày.");

            // ĂN UỐNG – phân tích DietNote
            var notes = last7
                .Where(e => !string.IsNullOrWhiteSpace(e.DietNote))
                .Select(e => e.DietNote!.ToLower())
                .ToList();

            if (notes.Any())
            {
                bool manySugary = notes.Any(n =>
                    n.Contains("trà sữa") || n.Contains("tra sua") ||
                    n.Contains("nước ngọt") || n.Contains("nuoc ngot") ||
                    n.Contains("đồ ngọt") || n.Contains("do ngot") ||
                    n.Contains("bánh ngọt") || n.Contains("banh ngot"));

                bool manyFried = notes.Any(n =>
                    n.Contains("chiên") || n.Contains("chien") ||
                    n.Contains("rán") || n.Contains("ran") ||
                    n.Contains("fast food") || n.Contains("đồ ăn nhanh"));

                bool fewVeg = !notes.Any(n =>
                    n.Contains("rau") || n.Contains("salad") ||
                    n.Contains("trái cây") || n.Contains("trai cay"));

                if (manySugary)
                    list.Add("Giảm bớt tần suất uống trà sữa/nước ngọt trong tuần (ví dụ từ 4–5 lần xuống 1–2 lần).");

                if (manyFried)
                    list.Add("Hạn chế đồ chiên/rán, ưu tiên các món luộc, hấp hoặc áp chảo ít dầu.");

                if (fewVeg)
                    list.Add("Thêm ít nhất 1 phần rau hoặc trái cây vào mỗi bữa chính để cải thiện chất lượng bữa ăn.");
            }

            // BMI note
            if (bmi.HasValue && bmi.Value >= 25m)
                list.Add("Kết hợp chế độ ăn ít đường, ít nước ngọt và ưu tiên rau xanh, đạm nạc để hỗ trợ giảm mỡ.");

            if (!list.Any())
                list.Add("Thói quen của bạn đang ở mức rất tốt. Hãy duy trì và ghi lại dữ liệu đều đặn để theo dõi lâu dài.");

            return list;
        }
    }
}
