using Microsoft.AspNetCore.Http;

namespace Aqarat.Application.Utilities
{
    public static class AppUrlHelper
    {
        private static IHttpContextAccessor _httpContextAccessor;

        public static void Configure(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public static string GetBaseUrl()
        {
            var request = _httpContextAccessor?.HttpContext?.Request;
            if (request == null) return string.Empty;

            return $"{request.Scheme}://{request.Host}";
        }

        public static string GetPropertyImageUrl(string fileName)
        {
            return $"{GetBaseUrl()}/uploads/properties/{fileName}";
        }

        public static string GetAdImageUrl(string fileName)
        {
            return $"{GetBaseUrl()}/uploads/advertisements/{fileName}";
        }

        public static string GetQRCodeUrl(string fileName)
        {
            return $"{GetBaseUrl()}/uploads/qrcodes/{fileName}";
        }

        public static string GetBusinessLogoUrl(string fileName)
        {
            return $"{GetBaseUrl()}/uploads/businesslogo/{fileName}";
        }

        // يمكنك إضافة مسارات أخرى حسب الحاجة... 
    }
}