using Aqarat.Web.Attributes;
using Aqarat.Web.DTOs;
using Aqarat.Web.Helpers;
using Aqarat.Web.Services.Implementations;
using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.Services.Sessions;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Globalization;
using System.Text.Json;

namespace Aqarat.Web.Controllers
{
    public class PropertyRequestController : Controller
    {
        private readonly IApiPropertyRequestService _propertyRequestApiService;
        private readonly AuthSessionManager _authSessionManager;
        private readonly ILogger<ApiPropertyRequestService> _logger;

        public PropertyRequestController(
            IApiPropertyRequestService propertyRequestApiService,
            AuthSessionManager authSessionManager,
            ILogger<ApiPropertyRequestService> logger)
        {
            _propertyRequestApiService = propertyRequestApiService;
            _authSessionManager = authSessionManager;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Details(long id)
        {
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var response = await _propertyRequestApiService.GetPropertyRequestDetailsByIdAsync(id, language);
            if (!response.IsSuccess || response.Data == null)
            {
                TempData["ErrorMessage"] = response.Message ?? "فشل في جلب بيانات العقار.";
                return RedirectToAction("Index", "Home");
            }
            return View(response.Data);
        }

        [HttpGet]
        public async Task<IActionResult> Review(long id, string? returnUrl = null)
        {
            var session = _authSessionManager.Get();

            if (session == null || string.IsNullOrEmpty(session.UserId))
            {
                return RedirectToAction("Login", "Account", new { showLoginMessage = true });
            }

            var result = await _propertyRequestApiService.GetPropertyRequestByIdAsync(id);

            if (!result.IsSuccess || result.Data == null)
            {
                TempData["ErrorMessage"] = result.Message ?? "Failed to load request details.";
                return LocalRedirect(this.GetSafeReturnUrl(returnUrl));
            }
            ViewBag.ReturnUrl = this.GetSafeReturnUrl(returnUrl);
            return View(result.Data); // PropertyRequestDto
        }

        [HttpGet]
        public async Task<IActionResult> Edit(long id, string? returnUrl = null)
        {
            var session = _authSessionManager.Get();

            if (session == null || string.IsNullOrEmpty(session.UserId))
            {
                return RedirectToAction("Login", "Account", new { showLoginMessage = true });
            }

            var result = await _propertyRequestApiService.GetPropertyRequestByIdAsync(id);

            if (!result.IsSuccess || result.Data == null)
            {
                TempData["ErrorMessage"] = result.Message ?? "Failed to load request details.";
                return LocalRedirect(this.GetSafeReturnUrl(returnUrl));
            }
            ViewBag.ReturnUrl = this.GetSafeReturnUrl(returnUrl);
            return View(result.Data); // PropertyRequestDto
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PropertyRequestDto model, string? returnUrl)
        {
            var safeReturn = this.GetSafeReturnUrl(returnUrl);

            var session = _authSessionManager.Get();

            if (session == null || string.IsNullOrEmpty(session.UserId))
            {
                return RedirectToAction("Login", "Account");
            }

            ModelState.Remove(nameof(model.UserId));
            model.UserId = session.UserId;

            if (!ModelState.IsValid) {
                ViewBag.ReturnUrl = safeReturn;
                return View(model);
            }
            // هنا أضف السطر
            var endpoint = string.Format(ApiEndpoints.EditPropertyRequest, model.Id);
            _logger.LogInformation($"PUT {endpoint} BODY: {System.Text.Json.JsonSerializer.Serialize(model, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })}");
            var result = await _propertyRequestApiService.EditPropertyRequestAsync(model);

            if (result.IsSuccess)
            {
                return LocalRedirect(safeReturn);
            }

            ModelState.AddModelError("", result.Message ?? "حدث خطأ أثناء تعديل الطلب.");
            ViewBag.ReturnUrl = safeReturn;
            return View(model);
        }



        [HttpGet]
        [RequireAbsherVerified]
        public IActionResult Create()
        {
            // لو فيه بيانات تحتاج تعبئتها مثل القوائم الديناميكية
            var session = _authSessionManager.Get();

            if (session == null || string.IsNullOrEmpty(session.UserId))
            {
                // المستخدم غير مسجل دخول
                return RedirectToAction("Login", "Account", new { showLoginMessage = true });
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePropertyRequestDto model)
        {
            var session = _authSessionManager.Get();

            if (session == null || string.IsNullOrEmpty(session.UserId))
            {
                // المستخدم غير مسجل دخول
                return RedirectToAction("Login", "Account");
            }
            ModelState.Remove(nameof(model.UserId));
            model.UserId = session.UserId;
            TryValidateModel(model);
            if (!ModelState.IsValid)
                return View(model);

            var result = await _propertyRequestApiService.CreatePropertyRequestAsync(model);

            if (result.IsSuccess)
            {
                return RedirectToAction("Show", "Message");
            }

            ModelState.AddModelError("", result.Message ?? "حدث خطأ أثناء إرسال الطلب.");
            return View(model);
        }

    }
}