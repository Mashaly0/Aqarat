using Aqarat.Web.DTOs;
using Aqarat.Web.Helpers;
using Aqarat.Web.Models.Sessions;
using Aqarat.Web.Services.Implementations;
using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.Services.Sessions;
using Aqarat.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;




namespace Aqarat.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IApiAccountService _accountService;
        private readonly IStringLocalizer<SharedResources> _localizer;
        private readonly RegistrationSessionManager _regSession;
        private readonly AuthSessionManager _authSession;

        public AccountController(IApiAccountService accountService, IStringLocalizer<SharedResources> localizer, RegistrationSessionManager regSession, AuthSessionManager authSession)
        {
            _accountService = accountService;
            _localizer = localizer;
            _regSession = regSession;
            _authSession = authSession;
        }

        [HttpGet]
        public async Task<IActionResult> RegisterStep3()
        {
            var user = _authSession.Get();
            if (user == null)
                return RedirectToAction("Login");

            var resp = await _accountService.GetFalLicensesAsync();
            if (!resp.IsSuccess)
                return RedirectToAction("RegisterStep2");

            var model = new RegisterStep3ViewModel
            {
                UserId = user.UserId,                                           // ← مهم
                Certificates = resp.Data
                    .Select(l => new CertificateInputModel
                    {
                        LicenseId = l.LicenseId,
                        LicenseName = l.LicenseName                           // ← مهم
                    })
                    .ToList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterStep3(RegisterStep3ViewModel model)
        {
            // 🟡 احتفظ بنسخة من جميع الشهادات الأصلية (مع LicenseId فقط)
            var originalCertificates = model.Certificates;

            // 🟢 صفِّ فقط الشهادات التي تم إدخال رقم لها
            var filledCertificates = model.Certificates
                .Where(c => !string.IsNullOrWhiteSpace(c.CertificateNumber))
                .ToList();

            // 🔴 لم يتم إدخال أي شهادة
            if (!filledCertificates.Any())
            {
                ModelState.AddModelError("", "يجب تعبئة شهادة واحدة على الأقل.");

                // 🧠 إعادة تحميل أسماء الرخص
                var licensesResp = await _accountService.GetFalLicensesAsync();
                if (licensesResp.IsSuccess)
                {
                    foreach (var cert in originalCertificates)
                    {
                        var license = licensesResp.Data.FirstOrDefault(l => l.LicenseId == cert.LicenseId);
                        if (license != null)
                            cert.LicenseName = license.LicenseName;
                    }
                }

                // ❗ أعد القيم الأصلية كاملة لعرض كل الحقول
                model.Certificates = originalCertificates;
                return View(model);
            }

            // ✅ استخدم فقط الشهادات التي بها مدخلات للإرسال
            model.Certificates = filledCertificates;

            var result = await _accountService.RegisterStep3Async(model);

            // 🟢 نجاح
            if (result.IsSuccess)
            {
                TempData["ResultMessage"] = result.Message;
                return RedirectToAction("Show", "Message");
            }

            // 🔴 فشل الإرسال: أعد القيم الأصلية وأعد تحميل أسماء الرخص
            model.Certificates = originalCertificates;

            var reloadLicensesResp = await _accountService.GetFalLicensesAsync();
            if (reloadLicensesResp.IsSuccess)
            {
                foreach (var cert in model.Certificates)
                {
                    var license = reloadLicensesResp.Data.FirstOrDefault(l => l.LicenseId == cert.LicenseId);
                    if (license != null)
                        cert.LicenseName = license.LicenseName;
                }
            }

            ModelState.AddModelError("", result.Message ?? "فشل في إرسال الشهادات.");
            return View(model);
        }

        public IActionResult RegisterSuccess()
        {
            var user = _authSession.Get();

            ViewBag.UserId = user.UserId;
            ViewBag.AqaratUniqueId = user.AqaratUniqueId;
            ViewBag.FullName = user.FullName;

            return View();
        }

        public async Task<IActionResult> RegisterStep2()
        {
            var regData = _regSession.Get();
            if (regData == null)
                return RedirectToAction("Login");

            var model = new RegisterStep2ViewModel();
            var result = await _accountService.GetFalLicensesAsync();
            model.Certificates = result.Data.Select(c => new CertificateInputModel()
            {
                CertificateNumber = c.LicenseName,
                LicenseName = c.LicenseName,
                LicenseId = c.LicenseId
            }).ToList();
            
             var sessionUserType = regData?.UserTypeName?.ToLower() ?? "seeker";
            model.isBusiness = sessionUserType.Contains("business");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterStep2(RegisterStep2ViewModel model, string? lat, string? lng)
        {

            ModelState.Remove(nameof(model.Latitude));
            ModelState.Remove(nameof(model.Longitude));
            if (double.TryParse(lat, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedLat))
            {
                model.Latitude = parsedLat;
            }

            if (double.TryParse(lng, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedLng))
            {
                model.Longitude = parsedLng;
            }
            TryValidateModel(model);

            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.RegisterStep2Async(model);

            if (result.IsSuccess)
            {
                string? userJson = result.Data?.ToString();

                if (!string.IsNullOrWhiteSpace(userJson))
                {
                    var dataElement = JsonSerializer.Deserialize<JsonElement>(userJson);

                    string userId = dataElement.TryGetProperty("userId", out var userIdProp)
                        ? userIdProp.GetString() ?? ""
                        : "";

                    string aqaratId = dataElement.TryGetProperty("aqaratUniqueId", out var aqaratIdProp)
                        ? aqaratIdProp.GetString() ?? ""
                        : "";

                    string firstName = dataElement.TryGetProperty("firstName", out var firstNameProp)
                        ? firstNameProp.GetString() ?? ""
                        : "";

                    string lastName = dataElement.TryGetProperty("lastName", out var lastNameProp)
                        ? lastNameProp.GetString() ?? ""
                        : "";

                    // ✅ تخزين الجلسة
                    _authSession.Set(new AuthSessionModel
                    {
                        Token = result.Token ?? "",
                        UserId = userId,
                        AqaratUniqueId = aqaratId,
                        FullName = $"{firstName} {lastName}"
                    });

                    return RedirectToAction("RegisterStep3");
                }

                else
                {
                    // Data غير متوفرة أو ليست JsonElement
                    ModelState.AddModelError("", "لم يتم العثور على بيانات المستخدم.");
                    return View(model);
                }
            }

            // فشل العملية - إظهار الرسالة للمستخدم
            ModelState.AddModelError("", result.Message ?? "حدث خطأ أثناء التسجيل.");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Success = false;
                return View(model);
            }

            if (model.MembershipType?.Trim().ToLower() == "broker" && string.IsNullOrWhiteSpace(model.BrokerSubtype))
            {
                ModelState.AddModelError("BrokerSubtype", _localizer["BrokerSubtypeRequired"] ?? "الرجاء اختيار نوع الوسيط العقاري.");
                return View(model);
            }

            var type = model.MembershipType?.Trim().ToLower();

            var userTypeId = type switch
            {
                "seeker" => AppConstants.UserTypePropertySeeker,
                "broker" when model.BrokerSubtype?.ToLower() == "individual" => AppConstants.UserTypeBrokerIndividual,
                "broker" when model.BrokerSubtype?.ToLower() == "business" => AppConstants.UserTypeBrokerCommercial,
                _ => AppConstants.UserTypePropertySeeker
            };

            var dto = new RegisterDto 
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                Password = model.Password,
                ReferrerAqaratUniqueId = model.ReferrerAqaratUniqueId,
                UserTypeId = Guid.Parse(userTypeId)
            };

            var result = await _accountService.RegisterAsync(dto);

            if (result?.IsSuccess == true)
            {
                var sessionModel = new RegistrationSessionModel
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    PhoneNumber = model.PhoneNumber,
                    Email = model.Email,
                    ReferrerAqaratUniqueId = model.ReferrerAqaratUniqueId,
                    UserTypeId = Guid.Parse(userTypeId),
                    UserTypeName = (model.MembershipType?.ToLower() == "broker" &&
                                    (model.BrokerSubtype?.ToLower() == "individual" || model.BrokerSubtype?.ToLower() == "business"))
                                    ? $"broker-{model.BrokerSubtype?.ToLower()}"
                                    : "seeker"
                };

                _regSession.Set(sessionModel);

                return RedirectToAction("Otp");
            }

            ViewBag.Success = false;
            ModelState.AddModelError(string.Empty, result?.Message ?? "حدث خطأ غير متوقع أثناء التسجيل.");
            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            // تحقق من حالة رقم الجوال قبل محاولة تسجيل الدخول
            var phoneCheck = await _accountService.CheckPhoneStatusAsync(model.PhoneNumber, language);

            if (!phoneCheck.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, phoneCheck.Message ?? "حدث خطأ أثناء التحقق من الرقم.");
                return View(model);
            }

            var messageCode = phoneCheck.Data.GetProperty("messageCode").GetString();

            switch (messageCode)
            {
                case "UserFullyRegistered":
                    ViewBag.ShowPassword = true;

                    if (string.IsNullOrWhiteSpace(model.Password))
                    {
                        ViewBag.InfoMessage = _localizer["PasswordRequired"];
                        return View(model); // توقف هنا فقط إذا لم يتم إدخال الباسورد بعد
                    }

                    break;

                case "PhoneNotVerified":
                    return RedirectToAction("Otp", new { phone = model.PhoneNumber });

                case "UserStepTwoIncomplete":
                    return RedirectToAction("CompleteRegistration", new { phone = model.PhoneNumber });

                case "UserNotFound":
                    TempData["Phone"] = model.PhoneNumber;
                    return RedirectToAction("Register");

                case "AccountDeletedContactSupport":
                    ModelState.AddModelError(string.Empty, "تم حذف الحساب. يرجى التواصل مع الدعم.");
                    ViewBag.ShowPassword = false;
                    return View(model);

                default:
                    ModelState.AddModelError(string.Empty, "استجابة غير متوقعة من الخادم.");
                    ViewBag.ShowPassword = false;
                    return View(model);
            }

            // نبدأ الآن محاولة تسجيل الدخول
            var dto = new LoginRequestDto
            {
                PhoneNumber = model.PhoneNumber,
                Password = model.Password
            };

            var result = await _accountService.LoginAsync(dto, language);

            if (result?.IsSuccess == true)
            {
                /*-------------------------------------------------------------
                 * (أ) تخزين التوكنات في الجلسة
                 *------------------------------------------------------------*/
                HttpContext.Session.SetString("Token", result.Token ?? "");
                HttpContext.Session.SetString("RefreshToken", result.RefreshToken ?? "");

                /*-------------------------------------------------------------
                 * (ب) استخراج البيانات الأساسية من result.Data
                 *------------------------------------------------------------*/
                var data = (JsonElement)result.Data!;
                var userId = data.GetProperty("userId").GetString()!;
                var firstName = data.GetProperty("firstName").GetString()!;
                var lastName = data.GetProperty("lastName").GetString()!;
                var aqaratUnique = data.GetProperty("aqaratUniqueId").GetString()!;
                var email = data.TryGetProperty("email", out var emailProp) ? emailProp.GetString() ?? "" : "";
                bool isVerifiedByAbsher = false;
                if (data.TryGetProperty("isVerifiedByAbsher", out var absherProp)) // لاحظ الحرف الصغير i
                {
                    if (absherProp.ValueKind == JsonValueKind.True || absherProp.ValueKind == JsonValueKind.False)
                    {
                        isVerifiedByAbsher = absherProp.GetBoolean();
                    }
                    else if (absherProp.ValueKind == JsonValueKind.String)
                    {
                        bool.TryParse(absherProp.GetString(), out isVerifiedByAbsher);
                    }
                }


                HttpContext.Session.SetString("FirstName", firstName);
                HttpContext.Session.SetString("LastName", lastName);
                HttpContext.Session.SetString("UserId", userId);
                HttpContext.Session.SetString("AqaratId", aqaratUnique);
                HttpContext.Session.SetString("PhoneNumber", model.PhoneNumber);
                HttpContext.Session.SetString("Email", email);
                HttpContext.Session.SetString("IsVerifiedByAbsher", isVerifiedByAbsher.ToString());

                _authSession.Set(new AuthSessionModel
                {
                    Token = result.Token ?? "",
                    UserId = userId,
                    AqaratUniqueId = aqaratUnique,
                    FullName = $"{firstName} {lastName}",
                    Email = email,
                    IsVerifiedByAbsher = isVerifiedByAbsher
                });



                /*-------------------------------------------------------------
                 * (ج) فكّ ترميز الـ JWT لاستخراج جميع الـ Claims (الأدوار)
                 *------------------------------------------------------------*/
                var jwtHandler = new JwtSecurityTokenHandler();
                var jwt = jwtHandler.ReadJwtToken(result.Token!);

                // كل Claims من نوع role
                var roleValues = jwt.Claims
                                    .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
                                    .Select(c => c.Value)
                                    .Distinct()
                                    .ToList();

                // يمكن تخزينها اختياريًا فى الجلسة
                HttpContext.Session.SetString("Roles", string.Join(",", roleValues));

                /*-------------------------------------------------------------
                 * (د) بناء قائمة الـ Claims
                 *------------------------------------------------------------*/
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, userId),
                    new Claim(ClaimTypes.Name, firstName),
                    new Claim("AqaratUniqueId", aqaratUnique),
                    new Claim("PhoneNumber", model.PhoneNumber),
                    new Claim("Email", email),
                    new Claim("IsVerifiedByAbsher", isVerifiedByAbsher.ToString())
                };

                // إضافة Claims الأدوار
                claims.AddRange(roleValues.Select(r => new Claim(ClaimTypes.Role, r)));

                /*-------------------------------------------------------------
                 * (هـ) تسجيل الدخول عبر الـ Cookie
                 *------------------------------------------------------------*/
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
                    });

                /*-------------------------------------------------------------
                 * (و) إعادة التوجيه للصفحة المطلوبة أو للصفحة الرئيسية
                 *------------------------------------------------------------*/
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }

            /*-------------------------------------------------------------
             * (ز) فشل تسجيل الدخول
             *------------------------------------------------------------*/
            ModelState.AddModelError(string.Empty, result?.Message ?? "بيانات الدخول غير صحيحة.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Otp()
        {
            var regData = _regSession.Get();

            //if (string.IsNullOrWhiteSpace(regData.PhoneNumber))
            //    return RedirectToAction("Register");

            var model = new OtpVerifyViewModel
            {
                PhoneNumber = regData.PhoneNumber
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Otp(OtpVerifyViewModel model)
        {
            var otpCode = $"{model.OtpDigit1}{model.OtpDigit2}{model.OtpDigit3}{model.OtpDigit4}";

            var dto = new VerifyOtpDto
            {
                PhoneNumber = model.PhoneNumber,
                OtpCode = otpCode
            };

            var result = await _accountService.VerifyOtpAsync(dto);
            return Json(result);
        }

        [HttpGet]
        public IActionResult PhoneVerified()
        {
            var regData = _regSession.Get();

            //if (string.IsNullOrWhiteSpace(regData.PhoneNumber) || string.IsNullOrWhiteSpace(regData.UserTypeName))
            //    return RedirectToAction("Register");

            ViewBag.Phone = regData.PhoneNumber;
            ViewBag.UserTypeName = regData.UserTypeName;

            return View();
        }

    }
}