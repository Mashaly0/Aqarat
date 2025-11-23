using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Aqarat.Web.DTOs;

namespace Aqarat.Web.ViewComponents.ApiHomepage
{
    public class BottomAdvertisementsViewComponent : ViewComponent
    {
        private readonly IApiHomepageService _apiHomepageService;

        public BottomAdvertisementsViewComponent(IApiHomepageService apiHomepageService)
        {
            _apiHomepageService = apiHomepageService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var result = await _apiHomepageService.GetBottomAdvertisementsAsync();

            if (!result.IsSuccess || result.Data is null)
                return View(new List<AdvertisementDto>());

            return View(result.Data);
        }
    }

}
