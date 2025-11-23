using Aqarat.Web.Attributes;
using Aqarat.Web.DTOs;
using Aqarat.Web.Helpers;
using Aqarat.Web.Models.Sessions;
using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.Services.Sessions;
using Aqarat.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using System.IO;

namespace Aqarat.Web.Controllers
{
    public class PropertyController : Controller
    {
        private readonly IApiPropertyService _propertyApiService;
        private readonly AddPropertySessionManager _addPropertySessionManager;

        public PropertyController(IApiPropertyService propertyApiService, AddPropertySessionManager addPropertySessionManager)
        {
            _propertyApiService = propertyApiService;
            _addPropertySessionManager = addPropertySessionManager;
        }


        public IActionResult Index([FromQuery]string lang)
        {
            return View();
        }
        private string? GetUserIdFromSession() => HttpContext.Session.GetString("UserId");

        private string ResolveLanguage()
        {
            var lang = HttpContext.Request.Headers["Accept-Language"].ToString();
            if (string.IsNullOrWhiteSpace(lang))
                lang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return lang.Split('-')[0]; // "ar" أو "en"
        }

        [HttpGet]
        public async Task<IActionResult> MyApprovedProperties(string? userId)
        {
            var model = new PropertyFilterViewModel();
            userId ??= GetUserIdFromSession();
            if (string.IsNullOrWhiteSpace(userId)) return View(model);

            model.UserId = userId;
            var lang = ResolveLanguage();

            var response = await _propertyApiService.GetPropertiesByUserIdAsync(userId, lang);
            model.Properties = response?.Data ?? new List<PropertyLiteDto>();
            if (response?.IsSuccess != true)
                ModelState.AddModelError(string.Empty, response?.Message ?? "Failed to load properties.");

            return View("MyApprovedProperties", model);
        }

        [HttpGet]
        public async Task<IActionResult> MyPendingProperties(string? userId)
        {
            var model = new PropertyFilterViewModel();
            userId ??= GetUserIdFromSession();
            if (string.IsNullOrWhiteSpace(userId)) return View(model);

            model.UserId = userId;
            var lang = ResolveLanguage();

            var response = await _propertyApiService.GetUnderReviewPropertiesByUserIdAsync(userId, lang);
            model.Properties = response?.Data ?? new List<PropertyLiteDto>();
            if (response?.IsSuccess != true)
                ModelState.AddModelError(string.Empty, response?.Message ?? "Failed to load properties.");

            return View("MyPendingProperties", model);
        }

        [HttpGet]
        public async Task<IActionResult> MyRejectedProperties(string? userId)
        {
            var model = new PropertyFilterViewModel();
            userId ??= GetUserIdFromSession();
            if (string.IsNullOrWhiteSpace(userId)) return View(model);

            model.UserId = userId;
            var lang = ResolveLanguage();

            var response = await _propertyApiService.GetRejectedPropertiesByUserIdAsync(userId, lang);
            model.Properties = response?.Data ?? new List<PropertyLiteDto>();
            if (response?.IsSuccess != true)
                ModelState.AddModelError(string.Empty, response?.Message ?? "Failed to load properties.");

            return View("MyRejectedProperties", model);
        }

        [HttpGet]
        public async Task<IActionResult> MyDraftProperties(string? userId)
        {
            var model = new PropertyFilterViewModel();
            userId ??= GetUserIdFromSession();
            if (string.IsNullOrWhiteSpace(userId)) return View(model);

            model.UserId = userId;
            var lang = ResolveLanguage();

            var response = await _propertyApiService.GetDraftPropertiesByUserIdAsync(userId, lang);
            model.Properties = response?.Data ?? new List<PropertyLiteDto>();
            if (response?.IsSuccess != true)
                ModelState.AddModelError(string.Empty, response?.Message ?? "Failed to load properties.");

            return View("MyDraftProperties", model);
        }





        [HttpGet]
        public async Task<IActionResult> GetProperties(string? userId)
        {
            var model = new PropertyFilterViewModel();

            if (!string.IsNullOrEmpty(userId))
            {
                model.UserId = userId;

                // استدعاء بيانات الوسيط العقاري
                var lang = HttpContext.Request.Headers["Accept-Language"].ToString();
                if (string.IsNullOrWhiteSpace(lang))
                    lang = "ar";

                var response = await _propertyApiService.GetBusinessOwnerInfoAsync(userId, lang);

                var result = await _propertyApiService.GetPropertiesAsync(model, lang);
                model.Properties = result.Data??new List<PropertyLiteDto>();


                if (response != null && response.IsSuccess && response.Data != null)
                {
                    ViewData["BusinessOwnerName"] = response.Data.BusinessOwnerName;
                    ViewData["BusinessOwnerLogo"] = response.Data.BusinessOwnerLogo;
                }
            }

            return View(model);
        }



        [HttpGet]
        public async Task<IActionResult> Details(long id)
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var response = await _propertyApiService.GetPropertyDetailsAsync(id, lang);
            if (!response.IsSuccess || response.Data == null)
            {
                TempData["ErrorMessage"] = response.Message ?? "فشل في جلب بيانات العقار.";
                return RedirectToAction("Index", "Home");
            }
            return View(response.Data);
        }



        [HttpGet]
        [RequireAbsherVerified]
        public IActionResult AddPropertyStepOne()
        {
            // ✅ اجلب UserId من الجلسة (Session)
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                // لو الجلسة غير موجودة، يمكن إعادة التوجيه لتسجيل الدخول
                return RedirectToAction("Login", "Account", new { showLoginMessage = true });
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddPropertyStepOne(CreatePropertyStepOneViewModel model)
        {
            // ✅ اجلب UserId من الجلسة (Session)
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                // لو الجلسة غير موجودة، يمكن إعادة التوجيه لتسجيل الدخول
                return RedirectToAction("Login", "Account", new { showLoginMessage = true });
            }
            model.UserId = userId;
            ModelState.Remove(nameof(model.UserId)); // ✅ أزل التحقق السابق من ModelState
            if (!ModelState.IsValid)
                return View(model);

            //var response = await _propertyApiService.CreateStepOneAsync(model);

            //if (response.IsSuccess && response.Data != null)
            //{
            // تحويل الـ Data إلى JsonElement أولاً
            //var json = (JsonElement)response.Data;

            // استخراج الـ PropertyId من الكائن المجهول داخل الـ JsonElement
            //long propertyId = json.GetProperty("propertyId").GetInt64();

            var sessionModel = new AddPropertySessionModel
            {
                //PropertyId = propertyId,
                UserId = model.UserId,
                Purpose = model.Purpose,
                RentType = model.RentType,
                RentMonthlyPrice = model.RentMonthlyPrice,
                RentYearlyPrice = model.RentYearlyPrice,
                SaleType = model.SaleType,
                SalePrice = model.SalePrice,
                IsNegotiable = model.IsNegotiable,
                CityId = model.CityId,
                CityName = model.CityName,
                DistrictName = model.DistrictName,
                DistrictId = model.DistrictId,
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                GoogleDistrict = model.GoogleDistrict,
                IsDraft = model.IsDraft
            };

            _addPropertySessionManager.Set(sessionModel);
            return RedirectToAction("AddPropertyStepTwo");
            //}

            //ModelState.AddModelError("", response.Message ?? "حدث خطأ أثناء حفظ البيانات.");
            return View(model);
        }


        [HttpGet]
        public IActionResult AddPropertyStepTwo()
        {
            var sessionModel = _addPropertySessionManager.Get();

            if (sessionModel == null)
            {
                // لم يتم تعبئة الخطوة الأولى
                return RedirectToAction("AddPropertyStepOne");
            }
            // مرّر الأسماء إلى الـ ViewBag (أو أنشئ ViewModel بسيط)
            ViewBag.CityName = sessionModel.CityName;
            ViewBag.DistrictName = sessionModel.DistrictName;
            ViewBag.CountryName = "Saudi Arabia"; // أو من إعدادات إن أردت
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddPropertyStepTwo(string Latitude, string Longitude, string GoogleDistrict)
        {
            var sessionModel = _addPropertySessionManager.Get();

            if (sessionModel == null)
            {
                return RedirectToAction("AddPropertyStepOne");
            }

            // محاولة تحويل القيم النصية إلى double
            double? lat = double.TryParse(Latitude, NumberStyles.Any, CultureInfo.InvariantCulture, out var latResult) ? latResult : null;
            double? lng = double.TryParse(Longitude, NumberStyles.Any, CultureInfo.InvariantCulture, out var lngResult) ? lngResult : null;


            // تحديث بيانات الجلسة
            sessionModel.Latitude = lat;
            sessionModel.Longitude = lng;
            sessionModel.GoogleDistrict = GoogleDistrict;

            // بناء الـ ViewModel من بيانات الجلسة
            var viewModel = new CreatePropertyStepOneViewModel
            {
                UserId = sessionModel.UserId!,
                Purpose = sessionModel.Purpose,
                RentType = sessionModel.RentType,
                RentMonthlyPrice = sessionModel.RentMonthlyPrice,
                RentYearlyPrice = sessionModel.RentYearlyPrice,
                SaleType = sessionModel.SaleType,
                SalePrice = sessionModel.SalePrice,
                PurchasePaymentType = sessionModel.PurchasePaymentType,
                IsNegotiable = sessionModel.IsNegotiable,
                CityId = sessionModel.CityId!.Value,
                DistrictId = sessionModel.DistrictId!.Value,
                Latitude = lat,
                Longitude = lng,
                GoogleDistrict = GoogleDistrict,
                IsDraft = true
            };

            var response = await _propertyApiService.CreateStepOneAsync(viewModel);

            if (response.IsSuccess && response.Data != null)
            {
                var json = (JsonElement)response.Data;
                long propertyId = json.GetProperty("propertyId").GetInt64();

                sessionModel.PropertyId = propertyId;
                _addPropertySessionManager.Set(sessionModel);

                return RedirectToAction("AddPropertyStepThree");
            }

            ModelState.AddModelError("", response.Message ?? "حدث خطأ أثناء حفظ البيانات.");
            return View();
        }



        [HttpGet]
        public IActionResult AddPropertyStepThree()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPropertyStepThree(AddPropertyStepThreeDto model)
        {
            var session = _addPropertySessionManager.Get();

            if (session == null || session.PropertyId == null)
                return RedirectToAction("AddPropertyStepOne");

            model.PropertyId = session.PropertyId.Value;
            session.PropertyCategoryId = model.PropertyCategoryId;
            session.PropertyTypeId = model.PropertyTypeId;
            _addPropertySessionManager.Set(session);
            var result = await _propertyApiService.CreateStepThreeAsync(model);

            if (result.IsSuccess)
                return RedirectToAction("AddPropertyStepFour");

            ModelState.AddModelError("", result.Message ?? "حدث خطأ أثناء الإرسال");
            return View(model);
        }

        [HttpGet]
        public IActionResult AddPropertyStepFour()
        {
            var session = _addPropertySessionManager.Get();

            if (session == null || session.PropertyId == null)
                return RedirectToAction("AddPropertyStepOne");

            ViewBag.PropertyCategoryId = session.PropertyCategoryId;
            ViewBag.PropertyTypeId = session.PropertyTypeId;

            var model = new AddPropertyStepFourDto
            {
                PropertyId = session.PropertyId.Value
            };

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> AddPropertyStepFour(AddPropertyStepFourDto model)
        {
            var session = _addPropertySessionManager.Get();

            if (session == null || session.PropertyId == null)
                return RedirectToAction("AddPropertyStepOne");

            model.PropertyId = session.PropertyId.Value;

            var result = await _propertyApiService.CreateStepFourAsync(model);

            if (result.IsSuccess)
                return RedirectToAction("AddPropertyStepFive");

            ModelState.AddModelError("", result.Message ?? "حدث خطأ أثناء الإرسال");
            return View(model);
        }


        [HttpGet]
        public IActionResult AddPropertyStepFive()
        {
            var session = _addPropertySessionManager.Get();
            var propertyId = session.PropertyId;
            ViewBag.PropertyId = propertyId;
            return View();
        }


        [HttpGet]
        public IActionResult AddPropertyStepSix()
        {
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPropertyStepSix(AddPropertyStepSixDto model)
        {
            var session = _addPropertySessionManager.Get();

            if (session == null || session.PropertyId == null)
                return RedirectToAction("AddPropertyStepOne");

            model.PropertyId = session.PropertyId.Value;

            if (Request.Form["HasLicense"] == "no")
                model.FalLicenseNumber = null;

            // Step final
            var result = await _propertyApiService.CreateStepSixAsync(model);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.Message ?? "حدث خطأ أثناء الحفظ.");
                return View(model);
            }

            // Finalize بعد Step6
            var finalizeResult = await _propertyApiService.FinalizePropertyAsync(session.PropertyId.Value);

            if (!finalizeResult.IsSuccess)
            {
                ModelState.AddModelError("", finalizeResult.Message ?? "فشل إتمام العقار.");
                return View(model);
            }

            // في حال نجاح كل شيء
            return RedirectToAction("Show", "Message");

        }

        [HttpGet]
        public async Task<IActionResult> Review(long id, string? returnUrl = null)
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var response = await _propertyApiService.GetFullDetailsForEditAsync(id, lang);

            if (!response.IsSuccess || response.Data == null)
            {
                TempData["ErrorMessage"] = response.Message ?? "فشل في جلب بيانات العقار.";
                return LocalRedirect(this.GetSafeReturnUrl(returnUrl));
            }
            ViewBag.ReturnUrl = this.GetSafeReturnUrl(returnUrl);
            var model = response.Data; // هنا يكون من نوع FullPropertyDetailsDto
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(long id, string? returnUrl = null)
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var response = await _propertyApiService.GetFullDetailsForEditAsync(id, lang);

            if (!response.IsSuccess || response.Data == null)
            {
                TempData["ErrorMessage"] = response.Message ?? "فشل في جلب بيانات العقار.";
                return LocalRedirect(this.GetSafeReturnUrl(returnUrl));
            }
            ViewBag.ReturnUrl = this.GetSafeReturnUrl(returnUrl);
            var model = response.Data; // هنا يكون من نوع FullPropertyDetailsDto
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(FullPropertyDetailsDto model, string? lat, string? lng, Guid? propertycategory, string? returnUrl)
        {
            var safeReturn = this.GetSafeReturnUrl(returnUrl);

            ModelState.Remove(nameof(model.Latitude));
            ModelState.Remove(nameof(model.Longitude));
            ModelState.Remove(nameof(model.Media));

            // تعيين lat/lng للـ DTO
            if (double.TryParse(lat, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedLat))
            {
                model.Latitude = parsedLat;
            }

            if (double.TryParse(lng, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedLng))
            {
                model.Longitude = parsedLng;
            }

            model.Media ??= new List<PropertyMediaDto>();

            // أعد تعيينها في ModelState يدويًا بحالة Valid
            if (ModelState.ContainsKey(nameof(model.Media)))
            {
                ModelState[nameof(model.Media)].Errors.Clear();
            }

            model.CategoryId = propertycategory;
            TryValidateModel(model);

            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = safeReturn;
                return View(model);
            }

            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var result = await _propertyApiService.EditPropertyAsync(model, lang);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.Message ?? "حدث خطأ أثناء حفظ التعديلات.");
                ViewBag.ReturnUrl = safeReturn;
                return View(model);
            }

            TempData["SuccessMessage"] = "تم تحديث العقار بنجاح.";
            return LocalRedirect(safeReturn);
        }




    }
}
