using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Aqarat.Web.Controllers
{
    public class PolicyController : Controller
    {
        private readonly IApiPolicyService _policyApiService;

        public PolicyController(IApiPolicyService policyApiService)
        {
            _policyApiService = policyApiService;
        }

        public async Task<IActionResult> Terms()
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var response = await _policyApiService.GetPolicyAsync("TermsAndConditions", lang);

            if (!response.IsSuccess) TempData["ErrorMessage"] = response.Message ?? "حصل خطأ أثناء جلب البيانات.";

            ViewBag.Content = response.Data;
            return View();
        }

        public async Task<IActionResult> Privacy()
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var response = await _policyApiService.GetPolicyAsync("PrivacyPolicies", lang);

            if (!response.IsSuccess) TempData["ErrorMessage"] = response.Message ?? "حصل خطأ أثناء جلب البيانات.";

            ViewBag.Content = response.Data;
            return View();
        }

        public async Task<IActionResult> IntellectualProperty()
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var response = await _policyApiService.GetPolicyAsync("IntellectualPropertyPolicy", lang);

            if (!response.IsSuccess) TempData["ErrorMessage"] = response.Message ?? "حصل خطأ أثناء جلب البيانات.";

            ViewBag.Content = response.Data;
            return View();
        }

    }

}
