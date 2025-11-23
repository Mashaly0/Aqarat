using Aqarat.Web.DTOs.Dashboard;
using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.Controllers
{

    public class InspectDto
    {
        public string resourceType { get; set; } // "user" | "ad" | "property" | ...
        public string resourceId { get; set; }
        public string returnUrl { get; set; }
    }


    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IApiDashboardService _apiDashboardService;
        private readonly IConfiguration _configuration;

        public DashboardController(IApiDashboardService apiDashboardService, IConfiguration configuration)
        {
            _apiDashboardService = apiDashboardService;
            _configuration = configuration;
        }

        // وسيط: يحدد المراجعة ثم يوجّه للأكشن المناسب بدون QueryString
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Inspect([FromForm] InspectDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.resourceType) || string.IsNullOrWhiteSpace(dto.resourceId))
                return RedirectToAction("Index");

            // فلاغ المراجعة + عنوان العودة (محلي فقط)
            TempData["IsReview"] = "1";
            TempData["ReturnUrl"] = (!string.IsNullOrEmpty(dto.returnUrl) && Url.IsLocalUrl(dto.returnUrl))
                ? dto.returnUrl
                : Url.Action("Index");

            // توجيه حسب نوع المورد (allowlist)
            switch (dto.resourceType.Trim().ToLowerInvariant())
            {
                case "user":
                    // Route مفضل: Dashboard/EditUser/{userId}
                    return RedirectToAction(nameof(EditUser), new { userId = dto.resourceId });

                case "ad":

                //case "listing":
                //  return RedirectToAction(nameof(EditAd), new { adId = dto.resourceId });

                //case "property":
                //   return RedirectToAction(nameof(EditProperty), new { propertyId = dto.resourceId });

                // أضف حالات أخرى عند الحاجة
                default:
                    TempData["Error"] = "نوع مورد غير مدعوم.";
                    return RedirectToAction("Index");
            }
        }



        public IActionResult Index()
        {
            // اجلب UserId من الجلسة (Session)
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                // لو الجلسة غير موجودة، يمكن إعادة التوجيه لتسجيل الدخول
                return RedirectToAction("Login", "Account", new { showLoginMessage = true });
            }
            return View();
        }

        #region 🏢 Offices
        public IActionResult AllOffices()
        {
            return View("Offices/AllOffices");
        }

        public IActionResult MainOffices()
        {
            return View("Offices/MainOffices");
        }

        public IActionResult BrokerIndividuals()
        {
            return View("Offices/BrokerIndividuals");
        }

        public IActionResult SubOffices()
        {
            return View("Offices/SubOffices");
        }

        public IActionResult PendingOffices()
        {
            return View("Offices/PendingOffices");
        }
        #endregion

        #region 👤 Owners
        public IActionResult AllOwners()
        {
            return View("Owners/AllOwners");
        }
        #endregion

        #region 👥 Users



        public IActionResult AllUsers()
        {
            return View("Users/AllUsers");
        }

        public async Task<IActionResult> EditUser(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return RedirectToAction("AllUsers");

            var response = await _apiDashboardService.GetUserDetailsForAdminAsync(userId);
            if (!response.IsSuccess || response.Data == null)
            {
                TempData["Error"] = response.Message ?? "خطأ أثناء جلب بيانات المستخدم.";
                return RedirectToAction("AllUsers");
            }

            bool isReview = string.Equals(TempData["IsReview"]?.ToString(), "1", StringComparison.Ordinal);
            string safeReturn = (TempData["ReturnUrl"] is string ru && Url.IsLocalUrl(ru)) ? ru : Url.Action("PendingOffices");
            ViewBag.IsReview = isReview;
            ViewBag.ReturnUrl = safeReturn;

            return View("Users/EditUser", response.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(AdminUserDetailsDto model)
        {
            ModelState.Remove("AllLicenses");

            if (string.IsNullOrWhiteSpace(model.User?.UserId))
            {
                TempData["Error"] = "UserId مفقود.";
                return RedirectToAction("AllUsers");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "البيانات غير صحيحة.";
                return View("Users/EditUser", model);
            }

            var dto = new AdminUpdateUserRequestDto
            {
                User = model.User,
                Certificates = model.UserCertificates
            };

            var json = System.Text.Json.JsonSerializer.Serialize(dto, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });

            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // 🔐 جلب التوكن من الجلسة
            var token = HttpContext.Session.GetString("Token");

            // ✅ اجلب الـ BaseUrl من الإعدادات
            var baseUrl = _configuration["ApiSettings:BaseUrl"]?.TrimEnd('/');
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                TempData["Error"] = "API BaseUrl غير مهيأ في الإعدادات.";
                return View("Users/EditUser", model);
            }

            // 🌐 تحديد اللغة من الـ Culture الحالي (اختياري)
            var lang = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName ?? "ar";

            using var client = new HttpClient
            {
                BaseAddress = new Uri(baseUrl)
            };
            client.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.AcceptLanguage.Add(
                new System.Net.Http.Headers.StringWithQualityHeaderValue(lang));

            if (!string.IsNullOrWhiteSpace(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            // ⚠️ لاحظ: لا تضع "/" في بداية المسار لأننا قصصنا "/" من الـ BaseUrl
            var response = await client.PutAsync($"api/web-dashboard/update-user?lang={lang}", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "تم تحديث المستخدم بنجاح.";
                return RedirectToAction("AllUsers");
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            TempData["Error"] = $"فشل في تحديث المستخدم. التفاصيل: {responseBody}";

            // إعادة جلب AllLicenses للعرض عند الفشل
            var getResponse = await _apiDashboardService.GetUserDetailsForAdminAsync(model.User.UserId);
            if (getResponse.IsSuccess && getResponse.Data != null)
            {
                model.AllLicenses = getResponse.Data.AllLicenses;
            }

            return View("Users/EditUser", model);
        }

        /*
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(AdminUserDetailsDto model)
        {
            ModelState.Remove("AllLicenses");

            if (string.IsNullOrWhiteSpace(model.User?.UserId))
            {
                TempData["Error"] = "UserId مفقود.";
                return RedirectToAction("AllUsers");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "البيانات غير صحيحة.";
                return View("Users/EditUser", model);
            }

            var dto = new AdminUpdateUserRequestDto
            {
                User = model.User,
                Certificates = model.UserCertificates
            };

            var json = System.Text.Json.JsonSerializer.Serialize(dto, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });

            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // 🔐 جلب التوكن من الجلسة
            var token = HttpContext.Session.GetString("Token");

            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7024"); // غيّر حسب بيئتك
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

            if (!string.IsNullOrWhiteSpace(token))
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            var response = await client.PutAsync($"/api/web-dashboard/update-user?lang=ar", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "تم تحديث المستخدم بنجاح.";
                return RedirectToAction("AllUsers");
            }

            var responseBody = await response.Content.ReadAsStringAsync();

            TempData["Error"] = $"فشل في تحديث المستخدم. التفاصيل: {responseBody}";

            // إعادة جلب AllLicenses للعرض عند الفشل
            var getResponse = await _apiDashboardService.GetUserDetailsForAdminAsync(model.User.UserId);
            if (getResponse.IsSuccess && getResponse.Data != null)
            {
                model.AllLicenses = getResponse.Data.AllLicenses;
            }

            return View("Users/EditUser", model);
        }
        */



        /*
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(AdminUserDetailsDto model)
        {

            ModelState.Remove("AllLicenses");

            if (string.IsNullOrWhiteSpace(model.User?.UserId))
            {
                TempData["Error"] = "UserId مفقود.";
                return RedirectToAction("AllUsers");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "البيانات غير صحيحة.";
                return View("Users/EditUser", model);
            }


            var dto = new AdminUpdateUserRequestDto
            {
                User = model.User,
                Certificates = model.UserCertificates
            };

            var responseUpdate = await _apiDashboardService.UpdateUserForAdminAsync(dto);

            if (responseUpdate.IsSuccess)
            {
                TempData["Success"] = responseUpdate.Message ?? "تم تحديث المستخدم بنجاح.";
                return RedirectToAction("AllUsers");
            }

            TempData["Error"] = responseUpdate.Message ?? "فشل في تحديث المستخدم.";

            // أعد ملء AllLicenses للعرض في الـ View
            var getResponse = await _apiDashboardService.GetUserDetailsForAdminAsync(model.User.UserId);
            if (getResponse.IsSuccess && getResponse.Data != null)
            {
                model.AllLicenses = getResponse.Data.AllLicenses;
            }

            return View("Users/EditUser", model);
        }
        */




        #endregion

        #region 🏠 Properties
        public IActionResult AllProperties()
        {
            ViewData["ApiBaseUrl"] = _configuration["ApiSettings:BaseUrl"]?.TrimEnd('/');
            return View("Properties/AllProperties");
        }

        public IActionResult PendingProperties()
        {
            return View("Properties/PendingProperties");
        }
        #endregion

        #region 📝 Property Requests
        public IActionResult AllPropertyRequests()
        {
            return View("PropertyRequests/AllPropertyRequests");
        }

        public IActionResult PendingPropertyRequests()
        {
            return View("PropertyRequests/PendingPropertyRequests");
        }
        #endregion

        #region 📢 Advertisements
        public IActionResult AllAdvertisements()
        {
            return View("Advertisements/AllAdvertisements");
        }

        public IActionResult PendingAdvertisements()
        {
            return View("Advertisements/PendingAdvertisements");
        }
        #endregion

        #region 💳 Payments
        public IActionResult AllPayments()
        {
            return View("Payments/AllPayments");
        }

        public IActionResult PendingPayments()
        {
            return View("Payments/PendingPayments");
        }
        #endregion

        #region 🔐 Roles & Admins
        public IActionResult AllRoles()
        {
            return View("Roles/AllRoles");
        }

        public IActionResult AllAdmins()
        {
            return View("Roles/AllAdmins");
        }
        #endregion

        #region ⚙️ Settings

        [Authorize(Roles = "Superadmin")]
        public async Task<IActionResult> SettingsGeneral()
        {
            try
            {
                var typesWithMappings = await _apiDashboardService.GetPropertyTypesWithMappingsAsync();
                var allAttributes = await _apiDashboardService.GetAllPropertyAttributesAsync();
                var allFeatures = await _apiDashboardService.GetAllPropertyFeaturesAsync();

                var residential = typesWithMappings
                    .FirstOrDefault(c => c.CategoryNameEn == "Residential");

                var commercial = typesWithMappings
                    .FirstOrDefault(c => c.CategoryNameEn == "Commercial");

                ViewBag.Residential = residential;
                ViewBag.Commercial = commercial;
                ViewBag.AllAttributes = allAttributes;
                ViewBag.AllFeatures = allFeatures;

                return View("Settings/SettingsGeneral");
            }
            catch (UnauthorizedAccessException)
            {

                // امسح التوكنات إن أردت
                HttpContext.Session.Clear();
                await HttpContext.SignOutAsync();

                // أعد التوجيه إلى صفحة تسجيل الدخول
                return RedirectToAction("Login", "Account", new { showUnauthorizedMessage = true });

            }
        }

        public IActionResult BasicSystemSettings()
        {
            return View("Settings/BasicSystemSettings");
        }


        #endregion

    }
}