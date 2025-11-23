using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Aqarat.Web.Controllers
{
    [Authorize]
    public class NafathController : Controller
    {
        private readonly IApiNafathService _nafathService;

        public NafathController(IApiNafathService nafathService)
        {
            _nafathService = nafathService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateRequest(string nationalId)
        {
            var result = await _nafathService.CreateRequestAsync(nationalId);
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> CheckStatus(string nationalId, string transId, string random)
        {
            var result = await _nafathService.CheckStatusAsync(nationalId, transId, random);
            return Json(result);
        }
    }
}