using Aqarat.Web.DTOs;
using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Aqarat.Web.Controllers
{
    public class MapController : BaseController
    {
        public MapController(IAppService service)
            : base(service)
        {

        }
        public async Task<IActionResult> Index(PropertyFilterViewModel? Data)
        {
            ViewBag.SearchData = Data;

            var _cities = base.AppService._apiDashboardService.GetCities(lang).Result;
            var _Citylist = _cities.Select(c => new SelectListItem() { Text = c.CityName, Value = c.CityId.ToString(), Selected = Data.CityId.HasValue && c.CityId == Data.CityId.Value }).ToList();
            _Citylist.Insert(0, new SelectListItem()
            {
                Value = "-1",
                Text = base.AppService._localizer["Select"]
            });
            ViewBag.Cities = _Citylist;
            ViewBag.Districts = new List<SelectListItem>()
            {
                new SelectListItem()
                {
                    Value ="-1",
                    Text = base.AppService._localizer["Select"]
                }
            };

            if (Data.CityId.HasValue && Data.DistrictId.HasValue)
            {
                var _distructs = base.AppService._apiDashboardService.GetDistrictsByCity(Data.CityId.Value, lang).Result;
                _distructs.Insert(0, new DistrictDto { DistrictId = -1, DistrictName = base.AppService._localizer["Select"] });
                ViewBag.Districts = _distructs.Select(c => new SelectListItem() { Text = c.DistrictName, Value = c.DistrictId.ToString(), Selected = Data.DistrictId.HasValue && c.DistrictId == Data.DistrictId.Value }).ToList();
            }

            var _categoryt = base.AppService._apiDashboardService.GetProperityCategories().Result;
            ViewBag.categoryt = _categoryt;
            ViewBag.PropertyType = new List<PropertyTypeDto>();

            var _PropertyType = base.AppService._apiDashboardService.GetPropertyTypesByCategory(null).Result;
            ViewBag.PropertyType = _PropertyType;

            var response = await base.AppService._propertyApiService.GetPropertiesAsync(Data, base.lang);

            if (response != null && response.IsSuccess && response.Data != null)
            {
                return View(response.Data);
            }

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> _Index(IFormCollection formcollection)
        {
            var _data = new PropertyFilterViewModel()
            {
                CategoryId = formcollection["CategoryId"].ToString()!=""? Guid.Parse(formcollection["CategoryId"]): null,
                CityId = formcollection["CityId"].ToString() != "-1" ? int.Parse(formcollection["CityId"]) : null,
                DistrictId = formcollection["DistrictId"].ToString() != "-1" ? int.Parse(formcollection["DistrictId"]) : null,
                MaxArea = formcollection["MaxArea"].ToString() != "" ? int.Parse(formcollection["MaxArea"]) : null,
                MinArea = formcollection["MinArea"].ToString() != "" ? int.Parse(formcollection["MinArea"]) : null,
                MaxBathrooms= formcollection["MaxBathrooms"].ToString() != "" ? int.Parse(formcollection["MaxBathrooms"]) : null,
                MaxRentPrice = formcollection["MaxPrice"].ToString() != "" ? int.Parse(formcollection["MaxPrice"]) : null,
                MinRentPrice =  formcollection["MinPrice"].ToString() != "" ? int.Parse(formcollection["MinPrice"]) : null,
                MaxRooms = formcollection["MaxRooms"].ToString() != "" ? int.Parse(formcollection["MaxRooms"]) : null,
                PropertyTypeId = formcollection["PropertyTypeId"].ToString() != "" ? Guid.Parse(formcollection["PropertyTypeId"]) : null,
                Purpose = formcollection["Purpose"].ToString() != "-1" ? int.Parse(formcollection["Purpose"]) : null,
            };

            var response = await base.AppService._propertyApiService.GetPropertiesAsync(_data, base.lang);

            return View(response.Data);
        }

        public async Task<IActionResult> Details([FromQuery]long id)
        {
            var _Details = await base.AppService._propertyApiService.GetPropertyDetailsAsync(id,lang);
            return View(_Details.Data);
        }
    }
}
