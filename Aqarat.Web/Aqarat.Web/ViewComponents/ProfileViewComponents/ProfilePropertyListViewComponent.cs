using Aqarat.Web.DTOs;
using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Aqarat.Web.ViewComponents.ProfileViewComponents
{
    public class ProfilePropertyListViewComponent : ViewComponent
    {
        private readonly IApiPropertyService _apiPropertyService;

        public ProfilePropertyListViewComponent(IApiPropertyService apiPropertyService)
        {
            _apiPropertyService = apiPropertyService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string kind, string? userId = null)
        {
            // نحاول نجيب الـ UserId من السيشن إذا ما انمرّر
            userId ??= HttpContext.Session.GetString("UserId");
            if (string.IsNullOrWhiteSpace(userId))
                return View("Empty"); // أو ترجع تنبيه للمستخدم

            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName; // "ar"/"en"

            ResponseDto<List<PropertyLiteDto>>? resp = kind?.ToLower() switch
            {
                "approved" or "accepted" => await _apiPropertyService.GetPropertiesByUserIdAsync(userId, lang),
                "pending" or "underreview" or "under-review" => await _apiPropertyService.GetUnderReviewPropertiesByUserIdAsync(userId, lang),
                "rejected" => await _apiPropertyService.GetRejectedPropertiesByUserIdAsync(userId, lang),
                "draft" or "drafts" => await _apiPropertyService.GetDraftPropertiesByUserIdAsync(userId, lang),
                _ => null
            };

            if (resp == null || !resp.IsSuccess || resp.Data == null || resp.Data.Count == 0)
                return View("Empty");

            return View("Default", resp.Data);
        }
    }
}
