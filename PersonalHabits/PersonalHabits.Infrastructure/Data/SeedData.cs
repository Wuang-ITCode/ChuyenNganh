using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PersonalHabits.Domain.Entities;
using PersonalHabits.Infrastructure.Data;

namespace PersonalHabits.Infrastructure.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var db = serviceProvider.GetRequiredService<AppDbContext>();

            // 1) Tạo role
            string[] roles = new[] { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2) Tạo tài khoản admin mặc định
            var adminEmail = "admin@ph.com";
            var adminUserName = "admin";
            var adminPassword = "Admin@123";

            var adminUser = await userManager.FindByNameAsync(adminUserName);

            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminUserName,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3) Tạo UserProfile cho admin nếu chưa có
            var existingProfile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == adminUser.Id);

            if (existingProfile == null)
            {
                db.UserProfiles.Add(new UserProfile
                {
                    UserId = adminUser.Id,
                    FullName = "Administrator",
                    Email = adminUser.Email!,
                    Gender = "Nam",
                    Occupation = "Admin hệ thống",
                    BirthDate = new DateTime(2000, 1, 1),
                    DefaultHeightCm = 170,
                    DefaultWeightKg = 65
                });

                await db.SaveChangesAsync();
            }
        }
    }
}
