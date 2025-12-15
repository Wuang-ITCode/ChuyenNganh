using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PersonalHabits.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedMealAndWorkoutTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "WorkoutTemplates",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "BmiCategory",
                table: "WorkoutTemplates",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MealPlanTemplates",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "BmiCategory",
                table: "MealPlanTemplates",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.InsertData(
                table: "MealPlanTemplates",
                columns: new[] { "Id", "BmiCategory", "Description", "Detail", "Name" },
                values: new object[,]
                {
                    { 1, "Bình thường", "Thực đơn cân bằng 3 bữa, phù hợp người có BMI bình thường muốn duy trì sức khỏe.", "\r\n<ul>\r\n<li><b>Bữa sáng:</b> 1 chén yến mạch + 1 quả chuối + 1 ly sữa ít đường.</li>\r\n<li><b>Bữa trưa:</b> 1 chén cơm gạo lứt, ức gà luộc, rau luộc, 1 chén canh.</li>\r\n<li><b>Bữa tối:</b> Salad rau xanh + cá hồi áp chảo + 1 quả cam.</li>\r\n<li><b>Snack:</b> Hạt điều/ hạnh nhân không muối, trái cây tươi.</li>\r\n</ul>", "Thực đơn giữ cân (BMI bình thường)" },
                    { 2, "Thừa cân", "Tập trung vào rau xanh, đạm nạc, hạn chế tinh bột tinh chế và đồ ngọt.", "\r\n<ul>\r\n<li><b>Bữa sáng:</b> Trứng luộc + dưa leo + 1 ly nước ấm mật ong.</li>\r\n<li><b>Bữa trưa:</b> 1/2 chén cơm gạo lứt, ức gà nướng, nhiều rau luộc.</li>\r\n<li><b>Bữa tối:</b> Salad ức gà/ cá ngừ, hạn chế tinh bột.</li>\r\n<li><b>Lưu ý:</b> Uống đủ 1.5–2 lít nước, tránh nước ngọt có gas, trà sữa.</li>\r\n</ul>", "Thực đơn giảm cân lành mạnh" },
                    { 3, "Thiếu cân", "Tăng khẩu phần tinh bột & đạm lành mạnh, chia nhỏ nhiều bữa.", "\r\n<ul>\r\n<li><b>Bữa sáng:</b> Bánh mì trứng ốp la + sữa tươi.</li>\r\n<li><b>Bữa trưa:</b> Cơm trắng, thịt bò xào rau, canh rau củ.</li>\r\n<li><b>Bữa tối:</b> Cơm, cá kho, canh bí đỏ, rau luộc.</li>\r\n<li><b>Snack:</b> Sữa chua, sinh tố bơ/ chuối, các loại hạt.</li>\r\n</ul>", "Thực đơn hỗ trợ tăng cân" }
                });

            migrationBuilder.InsertData(
                table: "WorkoutTemplates",
                columns: new[] { "Id", "BmiCategory", "Description", "Detail", "Name" },
                values: new object[,]
                {
                    { 1, "Bình thường", "Lý tưởng cho người BMI bình thường muốn duy trì thể lực.", "\r\n<ul>\r\n<li><b>30 phút</b> đi bộ nhanh hoặc chạy bộ nhẹ.</li>\r\n<li><b>15 phút</b> giãn cơ toàn thân.</li>\r\n<li><b>2–3 buổi/tuần</b> tập thêm tạ nhẹ hoặc chống đẩy, plank.</li>\r\n</ul>", "Combo vận động duy trì sức khỏe" },
                    { 2, "Thừa cân", "Tập trung cardio đốt mỡ kết hợp sức mạnh.", "\r\n<ul>\r\n<li><b>20–30 phút</b> đi bộ nhanh hoặc đạp xe.</li>\r\n<li><b>10 phút</b> bài tập HIIT nhẹ (jumping jacks, squat, mountain climber...).</li>\r\n<li><b>Kéo giãn cơ</b> sau khi tập để giảm đau mỏi.</li>\r\n</ul>", "Bài tập hỗ trợ giảm cân" },
                    { 3, "Thiếu cân", "Mục tiêu là kích thích cơ bắp và tăng cảm giác ăn ngon.", "\r\n<ul>\r\n<li><b>15–20 phút</b> đi bộ nhẹ, tập hít thở sâu.</li>\r\n<li><b>10–15 phút</b> bài tập bodyweight: squat, chống đẩy tường, plank.</li>\r\n<li><b>2–3 buổi/tuần</b>, không nên tập quá sức.</li>\r\n</ul>", "Bài tập nhẹ cho người thiếu cân/ mới bắt đầu" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MealPlanTemplates",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MealPlanTemplates",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MealPlanTemplates",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "WorkoutTemplates",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "WorkoutTemplates",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "WorkoutTemplates",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "WorkoutTemplates",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "BmiCategory",
                table: "WorkoutTemplates",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MealPlanTemplates",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "BmiCategory",
                table: "MealPlanTemplates",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }
    }
}
