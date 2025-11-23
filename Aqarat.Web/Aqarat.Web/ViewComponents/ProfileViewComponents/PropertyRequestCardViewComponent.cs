using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.ViewComponents.ProfileViewComponents
{
    public class PropertyRequestCardViewComponent : ViewComponent
    {

        private readonly IApiHomepageService _apiHomepageService;

        public PropertyRequestCardViewComponent(IApiHomepageService apiHomepageService)
        {
            _apiHomepageService = apiHomepageService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int status)
        {
            var lang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var result = await _apiHomepageService.GetPropertyRequestsByStatusAsync(status, lang);

            if (result == null || !result.IsSuccess || result.Data == null || !result.Data.Any())
                return View("Empty");

            return View("Default", result.Data); // Data = List<PropertyRequestSummaryDto>
        }



    }
}