using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.ViewComponents.ApiHomepage
{
    public class FeaturedPropertiesViewComponent : ViewComponent
    {
        private readonly IApiHomepageService _apiHomepageService;

        public FeaturedPropertiesViewComponent(IApiHomepageService apiHomepageService)
        {
            _apiHomepageService = apiHomepageService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var lang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var result = await _apiHomepageService.GetFeaturedPropertiesAsync(lang);

            if (result == null || !result.IsSuccess || result.Data == null || !result.Data.Any())
                return View("Empty");

            return View("Default", result.Data);
        }
    }
}