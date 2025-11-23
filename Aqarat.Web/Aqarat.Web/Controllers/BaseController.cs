using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;

namespace Aqarat.Web.Controllers
{
    public class BaseController : Controller
    {
        protected IAppService AppService;
        protected string lang => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

        public BaseController(IAppService appService)
        {
            AppService = appService;
        }
    }
}
