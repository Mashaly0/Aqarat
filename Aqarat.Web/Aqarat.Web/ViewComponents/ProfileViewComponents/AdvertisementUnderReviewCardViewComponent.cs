using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.ViewComponents.ProfileViewComponents
{
    public class AdvertisementUnderReviewCardViewComponent : ViewComponent
    {
        private readonly IApiAdvertisementService _apiAdvertisementService;
        private readonly IConfiguration _configuration;

        public AdvertisementUnderReviewCardViewComponent(
            IApiAdvertisementService apiAdvertisementService,
            IConfiguration configuration)
        {
            _apiAdvertisementService = apiAdvertisementService;
            _configuration = configuration;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var lang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
                return View("Empty");

            var result = await _apiAdvertisementService.GetUserUnderReviewAdsAsync(userId, lang);

            if (result == null || !result.IsSuccess || result.Data == null || !result.Data.Any())
                return View("Empty");

            ViewData["ApiBaseUrl"] = _configuration["ApiSettings:BaseUrl"]?.TrimEnd('/');

            return View("Default", result.Data);
        }
    }
}