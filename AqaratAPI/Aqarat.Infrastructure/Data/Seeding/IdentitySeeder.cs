using Aqarat.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Aqarat.Infrastructure.Data.Seeding
{
    public static class IdentitySeeder
    {
        public static async Task SeedSuperAdminAsync(IServiceProvider services)
        {
            var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = services.GetRequiredService<UserManager<ApplicationUser>>();

            // 1) Seed الدور SuperAdmin إذا ما كان موجود
            if (!await roleMgr.RoleExistsAsync(AppConstants.SuperAdmin))
            {
                await roleMgr.CreateAsync(new IdentityRole
                {
                    Id = AppConstants.SuperAdminId.ToString(),
                    Name = AppConstants.SuperAdmin,
                    NormalizedName = AppConstants.SuperAdmin.ToUpper()
                });
            }

            // ========== 1. مستخدم SuperAdmin ==========
            await SeedUserAsync(userMgr,
                userId: "user-superadmin-test-account",
                phone: "0532328393",
                firstName: "مدير",
                lastName: "النظام",
                email: "super@aqarat.vip",
                userTypeId: AppConstants.UserTypePropertySeeker, // افتراضًا أنه PropertySeeker
                aqaratUniqueId: "AQ0000001",
                roleName: AppConstants.SuperAdmin,
                password: "@AqaratRaed1980#"
            );

            // ========== 2. مستخدم جديد (Property Seeker) ==========
            await SeedUserAsync(userMgr,
                userId: "user-propertyseeker-test-account",
                phone: "0566666666",
                firstName: "مستخدم",
                lastName: "تجريبي",
                email: "seeker@aqarat.vip",
                userTypeId: AppConstants.UserTypePropertySeeker,
                aqaratUniqueId: "AQ0000002",
                roleName: AppConstants.PropertySeeker,   // هنا نخليه PropertySeeker
                password: "@SeekerTest1980#"
            );
        }



        private static async Task SeedUserAsync(
            UserManager<ApplicationUser> userMgr,
            string userId,
            string phone,
            string firstName,
            string lastName,
            string email,
            Guid userTypeId,
            string aqaratUniqueId,
            string roleName,
            string password)
        {
            // ✅ الأفضل نبحث بالـ UserName (رقم الجوال)
            var user = await userMgr.FindByNameAsync(phone);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    Id = userId,
                    UserName = phone,
                    PhoneNumber = phone,
                    PhoneNumberConfirmed = true,
                    IsPhoneVerified = true,
                    FirstName = firstName,
                    LastName = lastName,
                    UserTypeId = userTypeId,
                    AqaratUniqueId = aqaratUniqueId,
                    Email = email,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await userMgr.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"❌ Failed to create user {email}: {errors}");
                }
            }
            else
            {
                // Reset password لو كان موجود
                var token = await userMgr.GeneratePasswordResetTokenAsync(user);
                var result = await userMgr.ResetPasswordAsync(user, token, password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"❌ Failed to reset password for {email}: {errors}");
                }
            }

            // ✅ تأكد من ربط الدور
            if (!await userMgr.IsInRoleAsync(user, roleName))
                await userMgr.AddToRoleAsync(user, roleName);
        }




    }
}