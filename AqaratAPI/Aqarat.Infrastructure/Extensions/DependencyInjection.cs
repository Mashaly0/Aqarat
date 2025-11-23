using Aqarat.Application.Interfaces;
using Aqarat.Infrastructure.Data;
using Aqarat.Infrastructure.FileStorage;
using Aqarat.Infrastructure.Implementations;
using Aqarat.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Aqarat.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // 🔹 تسجيل الخدمات في `Dependency Injection`
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IPropertyService, PropertyService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IPropertyRequestService, PropertyRequestService>();
            services.AddScoped<IAdvertisementService, AdvertisementService>();
            services.AddScoped<IFavoriteService, FavoriteService>();
            services.AddScoped<ISettingService, SettingService>();
            services.AddScoped<IContactLogService, ContactLogService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IStaticContentService, StaticContentService>();
            services.AddScoped<IDistrictRatingService, DistrictRatingService>();
            services.AddScoped<IWebDashboardService, WebDashboardService>();
            services.AddHttpClient<INafathAuthService, NafathAuthService>();
            services.AddScoped<PropertyMediaStorageService>();
            services.AddScoped<AdvertisementStorageService>();
            services.AddScoped<QrCodeStorageService>();
            //********************************************************
            services.AddHttpClient<ISmsService, SmsService>();
            // 🔹 إبقاء `CommercialRegistrationStorageService` كـ `Singleton`
            services.AddSingleton<CommercialRegistrationStorageService>();



        }
    }
}