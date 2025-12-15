using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PersonalHabits.Domain.Entities;

namespace PersonalHabits.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // ==========================
        // 🔹 Các DbSet (bảng dữ liệu)
        // ==========================
        public DbSet<UserProfile> UserProfiles { get; set; } = default!;
        public DbSet<Goal> Goals { get; set; } = default!;
        public DbSet<HabitEntry> HabitEntries { get; set; } = default!;
        public DbSet<HealthRecord> HealthRecords { get; set; } = default!;
        public DbSet<UserStat> UserStats { get; set; } = default!;
        public DbSet<BmiRecord> BmiRecords { get; set; } = default!;

        public DbSet<MealPlanTemplate> MealPlanTemplates { get; set; } = default!;
        public DbSet<WorkoutTemplate> WorkoutTemplates { get; set; } = default!;

        // ==========================
        // 🔹 Cấu hình mô hình (Model)
        // ==========================
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ======================================
            // 1️⃣ Cấu hình UserProfile
            // ======================================
            builder.Entity<UserProfile>(entity =>
            {
                // Khóa chính = UserId, đồng thời FK sang AspNetUsers
                entity.HasKey(u => u.UserId);

                entity.HasOne<IdentityUser>()
                      .WithOne()
                      .HasForeignKey<UserProfile>(u => u.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(256);

                entity.Property(u => u.FullName)
                      .HasMaxLength(200);

                entity.Property(u => u.Gender)
                      .HasMaxLength(50);

                entity.Property(u => u.Occupation)
                      .HasMaxLength(200);

                // Precision cho chiều cao / cân nặng mặc định
                entity.Property(u => u.DefaultHeightCm)
                      .HasPrecision(5, 2);   // 999.99 cm

                entity.Property(u => u.DefaultWeightKg)
                      .HasPrecision(5, 2);   // 999.99 kg
            });

            // ======================================
            // 2️⃣ Cấu hình Goal
            // ======================================
            builder.Entity<Goal>(entity =>
            {
                entity.HasKey(g => g.Id);

                entity.HasIndex(g => g.UserId);

                entity.Property(g => g.TargetBMI)
                      .HasPrecision(5, 2);   // 99.99
            });

            // ======================================
            // 3️⃣ Cấu hình HabitEntry
            // ======================================
            builder.Entity<HabitEntry>(entity =>
            {
                entity.HasKey(h => h.Id);

                // Mỗi user chỉ có 1 HabitEntry cho 1 ngày
                entity.HasIndex(h => new { h.UserId, h.Date })
                      .IsUnique();

                // Giờ ngủ dạng decimal
                entity.Property(h => h.SleepHours)
                      .HasPrecision(4, 2);   // 12.50 giờ
            });

            // ======================================
            // 4️⃣ Cấu hình HealthRecord
            // ======================================
            builder.Entity<HealthRecord>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.HeightCm)
                      .HasPrecision(5, 2);

                entity.Property(x => x.WeightKg)
                      .HasPrecision(5, 2);

                entity.Property(x => x.BMI)
                      .HasPrecision(5, 2);
            });

            // ======================================
            // 5️⃣ Cấu hình UserStat
            // ======================================
            builder.Entity<UserStat>(entity =>
            {
                entity.HasKey(s => s.Id);

                // Hay dùng để query theo user + ngày
                entity.HasIndex(s => new { s.UserId, s.Date });

                // SleepHours / WaterLiters là double → không cần HasPrecision
            });

            // ======================================
            // 6️⃣ Cấu hình BmiRecord
            // ======================================
            builder.Entity<BmiRecord>(entity =>
            {
                entity.HasKey(b => b.Id);

                entity.Property(b => b.HeightCm)
                      .HasPrecision(5, 2);

                entity.Property(b => b.WeightKg)
                      .HasPrecision(5, 2);

                entity.Property(b => b.Bmi)
                      .HasPrecision(5, 2);   // 99.99
            });

            // ======================================
            // 7️⃣ Cấu hình MealPlanTemplate
            // ======================================
            builder.Entity<MealPlanTemplate>(entity =>
            {
                entity.HasKey(m => m.Id);

                entity.Property(m => m.Name)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(m => m.BmiCategory)
                      .IsRequired()
                      .HasMaxLength(50);

                // Detail có thể là HTML/text nên để nvarchar(max) mặc định
            });

            // ======================================
            // 8️⃣ Cấu hình WorkoutTemplate
            // ======================================
            builder.Entity<WorkoutTemplate>(entity =>
            {
                entity.HasKey(w => w.Id);

                entity.Property(w => w.Name)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(w => w.BmiCategory)
                      .IsRequired()
                      .HasMaxLength(50);
            });

            // ======================================
            // 9️⃣ Seed data cho MealPlanTemplate & WorkoutTemplate
            // ======================================

            builder.Entity<MealPlanTemplate>().HasData(
                new MealPlanTemplate
                {
                    Id = 1,
                    Name = "Thực đơn giữ cân (BMI bình thường)",
                    BmiCategory = "Bình thường",
                    Description = "Thực đơn cân bằng 3 bữa, phù hợp người có BMI bình thường muốn duy trì sức khỏe.",
                    Detail = @"
<ul>
<li><b>Bữa sáng:</b> 1 chén yến mạch + 1 quả chuối + 1 ly sữa ít đường.</li>
<li><b>Bữa trưa:</b> 1 chén cơm gạo lứt, ức gà luộc, rau luộc, 1 chén canh.</li>
<li><b>Bữa tối:</b> Salad rau xanh + cá hồi áp chảo + 1 quả cam.</li>
<li><b>Snack:</b> Hạt điều/ hạnh nhân không muối, trái cây tươi.</li>
</ul>"
                },
                new MealPlanTemplate
                {
                    Id = 2,
                    Name = "Thực đơn giảm cân lành mạnh",
                    BmiCategory = "Thừa cân",
                    Description = "Tập trung vào rau xanh, đạm nạc, hạn chế tinh bột tinh chế và đồ ngọt.",
                    Detail = @"
<ul>
<li><b>Bữa sáng:</b> Trứng luộc + dưa leo + 1 ly nước ấm mật ong.</li>
<li><b>Bữa trưa:</b> 1/2 chén cơm gạo lứt, ức gà nướng, nhiều rau luộc.</li>
<li><b>Bữa tối:</b> Salad ức gà/ cá ngừ, hạn chế tinh bột.</li>
<li><b>Lưu ý:</b> Uống đủ 1.5–2 lít nước, tránh nước ngọt có gas, trà sữa.</li>
</ul>"
                },
                new MealPlanTemplate
                {
                    Id = 3,
                    Name = "Thực đơn hỗ trợ tăng cân",
                    BmiCategory = "Thiếu cân",
                    Description = "Tăng khẩu phần tinh bột & đạm lành mạnh, chia nhỏ nhiều bữa.",
                    Detail = @"
<ul>
<li><b>Bữa sáng:</b> Bánh mì trứng ốp la + sữa tươi.</li>
<li><b>Bữa trưa:</b> Cơm trắng, thịt bò xào rau, canh rau củ.</li>
<li><b>Bữa tối:</b> Cơm, cá kho, canh bí đỏ, rau luộc.</li>
<li><b>Snack:</b> Sữa chua, sinh tố bơ/ chuối, các loại hạt.</li>
</ul>"
                }
            );

            builder.Entity<WorkoutTemplate>().HasData(
                new WorkoutTemplate
                {
                    Id = 1,
                    Name = "Combo vận động duy trì sức khỏe",
                    BmiCategory = "Bình thường",
                    Description = "Lý tưởng cho người BMI bình thường muốn duy trì thể lực.",
                    Detail = @"
<ul>
<li><b>30 phút</b> đi bộ nhanh hoặc chạy bộ nhẹ.</li>
<li><b>15 phút</b> giãn cơ toàn thân.</li>
<li><b>2–3 buổi/tuần</b> tập thêm tạ nhẹ hoặc chống đẩy, plank.</li>
</ul>"
                },
                new WorkoutTemplate
                {
                    Id = 2,
                    Name = "Bài tập hỗ trợ giảm cân",
                    BmiCategory = "Thừa cân",
                    Description = "Tập trung cardio đốt mỡ kết hợp sức mạnh.",
                    Detail = @"
<ul>
<li><b>20–30 phút</b> đi bộ nhanh hoặc đạp xe.</li>
<li><b>10 phút</b> bài tập HIIT nhẹ (jumping jacks, squat, mountain climber...).</li>
<li><b>Kéo giãn cơ</b> sau khi tập để giảm đau mỏi.</li>
</ul>"
                },
                new WorkoutTemplate
                {
                    Id = 3,
                    Name = "Bài tập nhẹ cho người thiếu cân/ mới bắt đầu",
                    BmiCategory = "Thiếu cân",
                    Description = "Mục tiêu là kích thích cơ bắp và tăng cảm giác ăn ngon.",
                    Detail = @"
<ul>
<li><b>15–20 phút</b> đi bộ nhẹ, tập hít thở sâu.</li>
<li><b>10–15 phút</b> bài tập bodyweight: squat, chống đẩy tường, plank.</li>
<li><b>2–3 buổi/tuần</b>, không nên tập quá sức.</li>
</ul>"
                }
            );
        }
    }
}
