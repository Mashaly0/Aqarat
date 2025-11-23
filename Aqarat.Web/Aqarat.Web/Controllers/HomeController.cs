using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;

namespace Aqarat.Web.Controllers;

public class HomeController : BaseController
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(IAppService appService,ILogger<HomeController> logger)
        :base(appService)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var _cities = base.AppService._apiDashboardService.GetCities(lang).Result;
        var _cityList = _cities.Select(c => new SelectListItem() { Text = c.CityName, Value = c.CityId.ToString() }).ToList();
        _cityList.Insert(0,new SelectListItem { Value = "-1", Text = base.AppService._localizer["Select"] });
        ViewBag.Cities = _cityList;


        var _categoryt = base.AppService._apiDashboardService.GetProperityCategories().Result
            .Select(c => new SelectListItem() { Text = lang == "ar" ? c.CategoryNameAr : c.CategoryNameEn, Value = c.CategoryId.ToString() }).ToList();

        _categoryt.Insert(0, new SelectListItem{ Value =Guid.Empty.ToString(), Text = base.AppService._localizer["Select"] });

        ViewBag.categoryt = _categoryt;

        var Featurs = base.AppService._apiDashboardService.GetAllPropertyFeaturesAsync().Result;
        ViewBag.Featurs = Featurs;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
