using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Aqarat.Web.DTOs;

namespace Aqarat.Web.ViewComponents.ApiHomepage
{
    // المسار: ViewComponents/TopAdvertisementsViewComponent.cs
    public class TopAdvertisementsViewComponent : ViewComponent
    {
        private readonly IApiHomepageService _apiHomepageService;

        public TopAdvertisementsViewComponent(IApiHomepageService apiHomepageService)
        {
            _apiHomepageService = apiHomepageService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var result = await _apiHomepageService.GetTopAdvertisementsAsync();

            if (!result.IsSuccess || result.Data is null)
                return View(new List<AdvertisementDto>());

            return View(result.Data);
        }
    }

}
