using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authorization;


namespace Aqarat.Web.Helpers
{
    public static class AuthorizationExtensions
    {
        /// <summary>
        /// يسجِّل كل سياسات التفويض المخصَّصة للتطبيق.
        /// استدعِها من Program.cs بدل كتابة السياسات هناك.
        /// </summary>
        public static IServiceCollection AddCustomAuthorizationPolicies(
            this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {


                // سياسة لوحة التحكُّم
                options.AddPolicy("CanAccessDashboard", policy => policy.RequireRole(
                    AppConstants.SuperAdmin));



            });

            return services;
        }

    }
}
