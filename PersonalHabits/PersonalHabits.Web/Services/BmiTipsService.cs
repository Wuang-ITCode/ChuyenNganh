using System;
using System.Linq;
using System.Text;
using PersonalHabits.Web.Models;

namespace PersonalHabits.Web.Services
{
    public interface IBmiTipsService
    {
        void ApplyTips(BmiViewModel model);
    }

    public class BmiTipsService : IBmiTipsService
    {
        public void ApplyTips(BmiViewModel model)
        {
            if (model == null) return;

            // 1) Xác định nhóm BMI + xu hướng (trend)
            BuildGroupAndTrend(model);

            // 2) Tips theo BMI
            if (!model.Bmi.HasValue)
            {
                SetGeneralTips(model);
                return;
            }

            var bmi = model.Bmi.Value;

            if (bmi < 18.5m) SetUnderTips(model);
            else if (bmi < 25m) SetNormalTips(model);
            else if (bmi < 30m) SetOverTips(model);
            else SetObeseTips(model);
        }

        // =========================
        // GROUP + TREND
        // =========================
        private static void BuildGroupAndTrend(BmiViewModel model)
        {
            // -------- BMI group key --------
            if (!model.Bmi.HasValue) model.BmiGroupKey = "unknown";
            else
            {
                var bmi = model.Bmi.Value;
                model.BmiGroupKey =
                    bmi < 18.5m ? "under" :
                    bmi < 25m ? "normal" :
                    bmi < 30m ? "over" : "obese";
            }

            // -------- PrevBmi (ưu tiên controller set) --------
            decimal? prev = model.PrevBmi;

            // Nếu controller chưa set PrevBmi, thử lấy từ History (nếu có >= 2 bản ghi)
            // NOTE: History của bạn thường là bản mới nhất trước (OrderByDescending).
            if (!prev.HasValue && model.Bmi.HasValue && model.History != null && model.History.Count >= 2)
            {
                // Bản trước đó (đứng sau bản mới nhất)
                prev = model.History[1]?.Bmi;
            }

            model.PrevBmi = prev;

            // -------- Delta + Trend text + Compare html --------
            if (model.Bmi.HasValue && prev.HasValue)
            {
                model.DeltaBmi = Math.Round(model.Bmi.Value - prev.Value, 2);

                var delta = model.DeltaBmi.Value;
                var abs = Math.Abs(delta);

                // Ngưỡng coi như "ổn định"
                const decimal stableThreshold = 0.05m;

                if (abs < stableThreshold)
                {
                    model.TrendText = "Ổn định";
                    model.CompareTextHtml =
                        $"<div class='mb-2'><span class='badge bg-light text-dark' style='border:1px solid rgba(148,163,184,.4);border-radius:999px;'>📌 Xu hướng: <strong>Ổn định</strong></span>" +
                        $"<div class='text-muted' style='font-size:.9rem;margin-top:6px;'>BMI gần như không thay đổi so với lần trước.</div></div>";
                }
                else if (delta > 0)
                {
                    model.TrendText = "Tăng";
                    model.CompareTextHtml =
                        $"<div class='mb-2'><span class='badge bg-light text-dark' style='border:1px solid rgba(148,163,184,.4);border-radius:999px;'>📌 Xu hướng: <strong>Tăng</strong></span>" +
                        $"<div class='text-muted' style='font-size:.9rem;margin-top:6px;'>BMI tăng khoảng <strong>+{delta:0.00}</strong> so với lần trước.</div></div>";
                }
                else
                {
                    model.TrendText = "Giảm";
                    model.CompareTextHtml =
                        $"<div class='mb-2'><span class='badge bg-light text-dark' style='border:1px solid rgba(148,163,184,.4);border-radius:999px;'>📌 Xu hướng: <strong>Giảm</strong></span>" +
                        $"<div class='text-muted' style='font-size:.9rem;margin-top:6px;'>BMI giảm khoảng <strong>{delta:0.00}</strong> so với lần trước.</div></div>";
                }
            }
            else
            {
                model.DeltaBmi = null;
                model.TrendText = null;
                model.CompareTextHtml = null;
            }
        }

        // =========================
        // GENERAL TIPS (chưa tính BMI)
        // =========================
        private static void SetGeneralTips(BmiViewModel model)
        {
            var head = model.CompareTextHtml ?? "";

            model.HeartTip = Wrap(head, Ul(
                "Tim mạch khỏe mạnh phụ thuộc nhiều vào vận động đều đặn và chế độ ăn lành mạnh.",
                "Duy trì đi bộ nhanh hoặc vận động nhẹ 20–30 phút mỗi ngày giúp cải thiện tuần hoàn máu.",
                "Hạn chế muối, đồ chiên rán và thực phẩm chế biến sẵn để tránh tăng huyết áp sớm."
            ));

            model.NutritionTip = Wrap(head, Ul(
                "Ăn uống cân bằng giúp cơ thể duy trì cân nặng và năng lượng ổn định.",
                "Mỗi bữa nên có rau xanh, đạm nạc (cá, trứng, thịt nạc) và tinh bột tốt (gạo lứt, khoai).",
                "Uống đủ 1,5–2 lít nước mỗi ngày để hỗ trợ trao đổi chất."
            ));

            model.MentalTip = Wrap(head, Ul(
                "Sức khỏe tinh thần ảnh hưởng trực tiếp đến thói quen ăn uống và sinh hoạt.",
                "Dành thời gian thư giãn, nghỉ ngơi hợp lý giúp giảm stress và cải thiện chất lượng giấc ngủ."
            ));

            model.ActivityTip = Wrap(head, Ul(
                "Vận động thường xuyên giúp duy trì cân nặng và tăng sức bền.",
                "Mục tiêu tối thiểu: 150 phút vận động mức vừa mỗi tuần."
            ));

            model.SleepTip = Wrap(head, Ul(
                "Ngủ đủ 7–9 giờ mỗi đêm giúp cơ thể phục hồi và ổn định hormone.",
                "Tránh dùng điện thoại hoặc caffeine sát giờ ngủ."
            ));
        }

        // =========================
        // UNDER / NORMAL / OVER / OBESE
        // =========================
        private static void SetUnderTips(BmiViewModel model)
        {
            var head = model.CompareTextHtml ?? "";

            model.HeartTip = Wrap(head, Ul(
                "Thiếu cân kéo dài có thể làm cơ tim yếu và giảm sức bền tim mạch.",
                "Tăng cân lành mạnh giúp tim hoạt động hiệu quả hơn.",
                "Nếu thường xuyên mệt mỏi, chóng mặt, nên kiểm tra sức khỏe tổng quát."
            ));

            model.NutritionTip = Wrap(head, Ul(
                "Tăng năng lượng nạp vào bằng cách chia 3 bữa chính + 1–2 bữa phụ mỗi ngày.",
                "Ưu tiên thực phẩm giàu đạm và chất béo tốt: cá hồi, trứng, sữa, bơ, các loại hạt.",
                "Tránh bỏ bữa, đặc biệt là bữa sáng."
            ));

            model.MentalTip = Wrap(head, Ul(
                "Thiếu năng lượng dễ gây mệt mỏi, kém tập trung và căng thẳng.",
                "Duy trì ăn uống đều đặn giúp tinh thần ổn định hơn."
            ));

            model.ActivityTip = Wrap(head, Ul(
                "Tập trung các bài tập tăng cơ nhẹ để cải thiện khối lượng cơ.",
                "Hạn chế cardio cường độ cao gây tiêu hao quá nhiều năng lượng."
            ));

            model.SleepTip = Wrap(head, Ul(
                "Ngủ đủ giúp cơ thể phục hồi và hỗ trợ tăng cân lành mạnh.",
                "Thiếu ngủ có thể làm giảm cảm giác thèm ăn."
            ));
        }

        private static void SetNormalTips(BmiViewModel model)
        {
            var head = model.CompareTextHtml ?? "";

            model.HeartTip = Wrap(head, Ul(
                "BMI bình thường cho thấy tim mạch đang ở trạng thái tốt.",
                "Duy trì vận động đều giúp phòng ngừa bệnh tim mạch lâu dài."
            ));

            model.NutritionTip = Wrap(head, Ul(
                "Tiếp tục duy trì chế độ ăn cân bằng, đa dạng thực phẩm.",
                "Hạn chế nước ngọt, đồ ăn vặt để tránh tăng cân không kiểm soát."
            ));

            model.MentalTip = Wrap(head, Ul(
                "Giữ lịch sinh hoạt đều đặn giúp tinh thần ổn định.",
                "Cân bằng giữa học tập/làm việc và nghỉ ngơi."
            ));

            model.ActivityTip = Wrap(head, Ul(
                "150–300 phút vận động mỗi tuần giúp duy trì thể lực.",
                "Kết hợp cardio và tập sức mạnh để giữ cơ bắp."
            ));

            model.SleepTip = Wrap(head, Ul(
                "Ngủ đủ giúp duy trì cân nặng và hiệu suất học tập/làm việc.",
                "Tránh thức khuya kéo dài."
            ));
        }

        private static void SetOverTips(BmiViewModel model)
        {
            var head = model.CompareTextHtml ?? "";

            model.HeartTip = Wrap(head, Ul(
                "Thừa cân làm tăng gánh nặng cho tim và mạch máu.",
                "Giảm cân từ từ giúp giảm nguy cơ tăng huyết áp và mỡ máu."
            ));

            model.NutritionTip = Wrap(head, Ul(
                "Giảm tinh bột tinh chế và đồ ngọt.",
                "Tăng rau xanh, chất xơ giúp no lâu và kiểm soát cân nặng.",
                "Ưu tiên đạm nạc (cá, ức gà, trứng, đậu) để giữ cơ khi giảm cân."
            ));

            model.MentalTip = Wrap(head, Ul(
                "Đặt mục tiêu giảm cân nhỏ giúp tránh áp lực tâm lý.",
                "Không tự trách bản thân khi tiến trình chậm."
            ));

            model.ActivityTip = Wrap(head, Ul(
                "Tăng dần vận động: đi bộ nhanh, đạp xe 30–45 phút/ngày.",
                "Kết hợp tập sức mạnh để tăng trao đổi chất."
            ));

            model.SleepTip = Wrap(head, Ul(
                "Thiếu ngủ làm tăng cảm giác thèm ăn.",
                "Ngủ đủ giúp kiểm soát cân nặng tốt hơn."
            ));
        }

        private static void SetObeseTips(BmiViewModel model)
        {
            var head = model.CompareTextHtml ?? "";

            model.HeartTip = Wrap(head, Ul(
                "Béo phì làm tăng rõ rệt nguy cơ tim mạch và tiểu đường.",
                "Nên theo dõi huyết áp, mỡ máu và đường huyết định kỳ."
            ));

            model.NutritionTip = Wrap(head, Ul(
                "Ưu tiên giảm calo bền vững, tránh nhịn ăn cực đoan.",
                "Ăn tại nhà giúp kiểm soát khẩu phần tốt hơn.",
                "Giảm đồ uống có đường (nước ngọt, trà sữa) là bước hiệu quả nhất."
            ));

            model.MentalTip = Wrap(head, Ul(
                "Giảm cân là hành trình dài, cần kiên nhẫn.",
                "Tập trung xây dựng thói quen thay vì chỉ nhìn vào cân nặng."
            ));

            model.ActivityTip = Wrap(head, Ul(
                "Bắt đầu nhẹ nhàng để tránh chấn thương.",
                "Vận động đều mỗi ngày quan trọng hơn tập quá nặng."
            ));

            model.SleepTip = Wrap(head, Ul(
                "Ngủ đủ giúp ổn định hormone và kiểm soát cơn đói.",
                "Nếu ngáy nhiều hoặc ngủ không sâu, nên đi khám."
            ));
        }

        // =========================
        // HTML helpers
        // =========================
        private static string Wrap(string headHtml, string ulHtml)
            => string.IsNullOrWhiteSpace(headHtml) ? ulHtml : (headHtml + ulHtml);

        private static string Ul(params string[] items)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<ul>");
            foreach (var it in items.Where(x => !string.IsNullOrWhiteSpace(x)))
                sb.AppendLine($"  <li>{it}</li>");
            sb.AppendLine("</ul>");
            return sb.ToString();
        }
    }
}
