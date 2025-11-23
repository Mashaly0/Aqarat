using Aqarat.Web.DTOs;
using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.ViewComponents.ApiHomepage
{
    public class FeaturedPartnersViewComponent : ViewComponent
    {
        private readonly IApiHomepageService _apiHomepageService;

        public FeaturedPartnersViewComponent(IApiHomepageService apiHomepageService)
        {
            _apiHomepageService = apiHomepageService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var result = await _apiHomepageService.GetFeaturedPartnersAsync();

            if (!result.IsSuccess || result.Data == null)
                return View(new List<FeaturedPartnerDto>());

            return View(result.Data);
        }
    }
}