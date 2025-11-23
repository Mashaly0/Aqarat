using Aqarat.Web.DTOs;
using Aqarat.Web.DTOs.Dashboard;
using Aqarat.Web.Services.Implementations;
using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.ViewComponents.PropertyViewComponents
{
    [ViewComponent(Name = "PropertyList")]
    public class PropertyListViewComponent : ViewComponent
    {
        private readonly IApiPropertyService _apiPropertyService;

        public PropertyListViewComponent(IApiPropertyService apiPropertyService)
        {
            _apiPropertyService = apiPropertyService;
        }

        public async Task<IViewComponentResult> InvokeAsync(List<PropertyLiteDto> filters)
        {
            return View(filters);
        }
    }
}
