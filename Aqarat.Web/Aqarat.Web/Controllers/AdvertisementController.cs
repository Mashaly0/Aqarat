using Aqarat.Web.DTOs;
using Aqarat.Web.Filters;
using Aqarat.Web.Services.Implementations;
using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.Services.Sessions;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.Controllers
{
    public class AdvertisementController : Controller
    {

        private readonly IApiAdvertisementService _advertisementService;
        private readonly AuthSessionManager _authSessionManager;

        public AdvertisementController(IApiAdvertisementService advertisementService, AuthSessionManager authSessionManager)
        {
            _advertisementService = advertisementService;
            _authSessionManager = authSessionManager;
        }

        [HttpGet]
        public async Task<IActionResult> Details(long id)
        {
            var result = await _advertisementService.GetAllAdvertisementsAsync();

            if (!result.IsSuccess || result.Data == null)
            {
                TempData["ErrorMessage"] = result.Message ?? "فشل في جلب البيانات.";
                return RedirectToAction("Index");
            }

            var ad = result.Data.FirstOrDefault(x => x.Id == id);
            if (ad == null)
            {
                TempData["ErrorMessage"] = "الإعلان غير موجود.";
                return RedirectToAction("Index");
            }

            return View(ad);
        }

        [HttpGet]
        public async Task<IActionResult> Review(long id)
        {
            var result = await _advertisementService.GetAllAdvertisementsAsync();

            if (!result.IsSuccess || result.Data == null)
            {
                TempData["ErrorMessage"] = result.Message ?? "فشل في جلب البيانات.";
                return RedirectToAction("Index");
            }

            var ad = result.Data.FirstOrDefault(x => x.Id == id);
            if (ad == null)
            {
                TempData["ErrorMessage"] = "الإعلان غير موجود.";
                return RedirectToAction("Index");
            }

            return View(ad);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var result = await _advertisementService.GetAllAdvertisementsAsync();

            if (!result.IsSuccess || result.Data == null)
            {
                TempData["ErrorMessage"] = result.Message ?? "فشل في جلب البيانات.";
                return RedirectToAction("Index");
            }

            var ad = result.Data.FirstOrDefault(x => x.Id == id);
            if (ad == null)
            {
                TempData["ErrorMessage"] = "الإعلان غير موجود.";
                return RedirectToAction("Index");
            }

            return View(ad);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AdvertisementEditDto model, IFormFile? ImageFile)
        {
            if (!ModelState.IsValid) return View(model);

            // احتساب الأيام إذا لزم
            if (model.StartDate != default && model.DurationInDays <= 0 &&
                DateTime.TryParse(Request.Form["AdEndDate"], out var endDate))
            {
                var days = (endDate.Date - model.StartDate.Date).Days + 1;
                if (days >= 2) model.DurationInDays = days;
            }

            // مرر DTO التحديث للسيرفس
            var result = await _advertisementService.UpdateAdvertisementAsync(
                new AdvertisementDto
                {
                    Id = model.Id,
                    Position = model.Position,
                    ClickUrl = model.ClickUrl,
                    DurationInDays = model.DurationInDays,
                    StartDate = model.StartDate,
                    IsActive = model.IsActive,
                    IsVerified = model.IsVerified,
                    IsDeleted = model.IsDeleted
                },
                ImageFile
            );

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Message ?? "حدث خطأ أثناء الحفظ.");
                return View(model);
            }

            TempData["SuccessMessage"] = "تم تحديث الإعلان بنجاح.";
            return RedirectToAction("Index", "Home");
        }




        [EnsureLoggedIn]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CreateAdvertisementDto model)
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

            var result = await _advertisementService.CreateAdvertisementAsync(model);

            if (result.IsSuccess)
            {
                return RedirectToAction("Show", "Message");
            }

            ModelState.AddModelError("", result.Message ?? "حدث خطأ أثناء إرسال الإعلان.");
            return View(model);
        }

    }
}
