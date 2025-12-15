using PersonalHabits.Web.Models;

namespace PersonalHabits.Web.Services
{
    public static class BmiAdviceService
    {
        public static DailyHabitPlan BuildDailyPlan(decimal bmi, string? gender)
        {
            var plan = new DailyHabitPlan();

            // Chuẩn hóa giới tính (Nam / Nữ / khác)
            var g = (gender ?? "").Trim().ToLower();
            bool isMale = g.StartsWith("nam");                 // "Nam"
            bool isFemale = g.StartsWith("nữ") || g.StartsWith("nu"); // "Nữ"

            // ================== THIẾU CÂN ==================
            if (bmi < 18.5m)
            {
                plan.LevelName = "Thiếu cân";
                plan.Summary = "Nên tăng cân lành mạnh thông qua tăng cơ và cải thiện chế độ ăn.";

                plan.SleepHours = 7.5m;
                plan.WorkoutMinutes = isMale ? 30 : 25;
                plan.WaterMl = 1800;

                plan.DietAdvice =
                    "• Tăng lượng calo mỗi ngày bằng cách thêm 1–2 bữa phụ.\n" +
                    "• Ăn nhiều thực phẩm giàu đạm: trứng, sữa, ức gà, cá, đậu, hạt.\n" +
                    "• Tăng cơm/gạo lứt, khoai, yến mạch, bánh mì đen.\n" +
                    "• Không bỏ bữa sáng và hạn chế bỏ bữa tối.";

                plan.WorkoutAdvice =
                    "Tập trung vào bài tăng cơ, không đốt quá nhiều calo:\n" +
                    "- 3–4 buổi/tuần: squat, chống đẩy, plank, hip thrust.\n" +
                    "- Mỗi buổi 20–30 phút, nghỉ giữa các hiệp 60–90 giây.\n" +
                    (isMale
                        ? "- Có thể thêm tạ tay nhẹ để kích thích cơ bắp."
                        : "- Ưu tiên bài giúp dáng đẹp, tăng vòng 2–3 một cách tự nhiên.");

                plan.ExtraNote =
                    "Ngủ trước 23h, uống sữa hoặc ăn nhẹ trước khi ngủ 1 tiếng. " +
                    "Tăng cân 0.3–0.5 kg/tuần là hợp lý.";

                plan.WorkoutVideoUrl = isMale
                    ? "https://www.youtube.com/results?search_query=full+body+workout+for+skinny+men"
                    : "https://www.youtube.com/results?search_query=full+body+workout+for+skinny+women";
            }
            // ================== BÌNH THƯỜNG ==================
            else if (bmi < 25m)
            {
                plan.LevelName = "Bình thường";
                plan.Summary = "Thể trạng cân đối – tiếp tục duy trì thói quen tốt.";

                plan.SleepHours = 7.5m;
                plan.WorkoutMinutes = isMale ? 40 : 35;
                plan.WaterMl = 2000;

                plan.DietAdvice =
                    "• Ăn đủ 3 bữa chính + 1 bữa phụ nhẹ (trái cây, sữa chua).\n" +
                    "• Ưu tiên rau xanh, trái cây, cá, ức gà, đậu.\n" +
                    "• Hạn chế nước ngọt có gas, trà sữa, đồ chiên.";

                plan.WorkoutAdvice =
                    "Mục tiêu giữ dáng và duy trì sức bền:\n" +
                    "- 3–4 buổi/tuần: 20–25 phút cardio (đi bộ nhanh, chạy chậm, đạp xe).\n" +
                    "- 2 buổi/tuần tập toàn thân (squat, plank, chống đẩy, lunge).\n" +
                    (isFemale
                        ? "- Có thể thêm các bài mông – đùi – bụng để dáng đẹp hơn."
                        : "- Có thể tăng dần mức tạ để phát triển cơ bắp.");

                plan.ExtraNote =
                    "Tránh thức khuya, uống đủ nước, không lạm dụng đồ ngọt.";

                plan.WorkoutVideoUrl = isMale
                    ? "https://www.youtube.com/results?search_query=30+minute+full+body+workout+men"
                    : "https://www.youtube.com/results?search_query=30+minute+full+body+workout+women";
            }
            // ================== THỪA CÂN ==================
            else if (bmi < 30m)
            {
                plan.LevelName = "Thừa cân";
                plan.Summary = "Cần giảm mỡ, cải thiện sức bền tim mạch.";

                plan.SleepHours = 7.5m;
                plan.WorkoutMinutes = isMale ? 50 : 45;
                plan.WaterMl = 2200;

                plan.DietAdvice =
                    "• Giảm cơm trắng, bún, mì; thay bằng gạo lứt, khoai, yến mạch.\n" +
                    "• Cắt giảm nước ngọt, trà sữa, bánh kẹo.\n" +
                    "• Mỗi bữa ăn ≥ 1/2 đĩa là rau, 1 phần đạm nạc (gà, cá, đậu).\n" +
                    "• Không ăn khuya sau 21h.";

                plan.WorkoutAdvice =
                    "Mục tiêu: đốt mỡ + bảo vệ khớp:\n" +
                    "- Mỗi ngày 30 phút cardio: đi bộ nhanh, chạy chậm, nhảy dây hoặc đạp xe.\n" +
                    "- 3 buổi/tuần thêm bài tập cơ trung bình: squat, bridge, plank, chống đẩy trên ghế.\n" +
                    (isFemale
                        ? "- Ưu tiên bài low-impact nếu dễ đau gối."
                        : "- Có thể thêm bài HIIT cường độ vừa 1–2 buổi/tuần nếu sức khỏe cho phép.");

                plan.ExtraNote =
                    "Luôn khởi động kỹ trước khi tập và giãn cơ sau khi tập để tránh chấn thương.";

                plan.WorkoutVideoUrl = isMale
                    ? "https://www.youtube.com/results?search_query=fat+burn+cardio+workout+for+men"
                    : "https://www.youtube.com/results?search_query=low+impact+fat+burn+workout+for+women";
            }
            // ================== BÉO PHÌ ==================
            else
            {
                plan.LevelName = "Béo phì";
                plan.Summary = "Cần giảm cân an toàn để bảo vệ tim mạch và khớp.";

                plan.SleepHours = 8m;
                plan.WorkoutMinutes = 30;
                plan.WaterMl = 2000;

                plan.DietAdvice =
                    "• Cắt giảm tối đa đồ chiên, nước ngọt, thức ăn nhanh.\n" +
                    "• Ăn nhiều rau, canh, salad; tăng đạm nạc (gà, cá, đậu).\n" +
                    "• Chia nhỏ bữa ăn 4–5 bữa/ngày để tránh đói quá rồi ăn nhiều.\n" +
                    "• Tuyệt đối hạn chế ăn khuya.";

                plan.WorkoutAdvice =
                    "Tập nhẹ, ưu tiên bảo vệ khớp:\n" +
                    "- 20–30 phút đi bộ chậm hoặc đạp xe nhẹ mỗi ngày (có thể chia 2 lần).\n" +
                    "- Thêm bài giãn cơ, yoga, hít thở sâu.\n" +
                    "- Nếu thấy đau ngực, khó thở, chóng mặt → dừng ngay và đi khám.";

                plan.ExtraNote =
                    "Nên tham khảo ý kiến bác sĩ nếu có bệnh nền. Giảm 0.5–1 kg/tuần là an toàn.";

                plan.WorkoutVideoUrl = isMale
                    ? "https://www.youtube.com/results?search_query=walking+workout+for+obese+men"
                    : "https://www.youtube.com/results?search_query=walking+workout+for+obese+women";
            }

            return plan;
        }
    }
}
