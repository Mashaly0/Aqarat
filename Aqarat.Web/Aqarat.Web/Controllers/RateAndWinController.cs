using System.Security.Claims;
using Aqarat.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using YourApp.Web.ViewModels;
using System.Text.Json;
using Aqarat.Web.Services.Interfaces;



public class RateAndWinController : Controller
{

    private const string RatingTokenSessionKey = "RatingToken";
    private readonly IApiAccountService _ratingApi;

    public RateAndWinController(IApiAccountService ratingApi)
    {
        _ratingApi = ratingApi;
    }


    [HttpGet]
    public IActionResult DrawPrize2()
    {
        return View();  // return your DrawPrize.cshtml that contains the spinning names
    }


    [Authorize]
    [HttpGet]
    public async Task<IActionResult> DrawPrize()
    {

        // 1) تأكد من أن المستخدم مصادق ولديه Claim باسم "AqaratUniqueId"
        var uniqueId = User.FindFirst("AqaratUniqueId")?.Value;
        if (uniqueId != "AQ00000001")
        {
            // إذا غير مطابق → ممنوع الدخول
            return RedirectToAction("Index", "Home");
        }

        var culture = System.Globalization.CultureInfo.CurrentUICulture;
        var isArabic = culture.TwoLetterISOLanguageName == "ar";

        // 1) جلب الأسماء الحقيقية
        var namesList = await _ratingApi.GetRegisteredMembersAsync(isArabic ? "ar" : "en");

        // 2) دمج الحقول في سلسلة واحدة لكل مشارك
        var names = namesList
            .Select(x => $"{x.FirstName} {x.LastName} {x.PhoneNumber}".Trim())
            .ToList();

        if (!names.Any())
            names.Add(isArabic ? "لا يوجد مشاركين" : "No participants found");

        var model = new PrizeDrawViewModel
        {
            Names = names,
            IsArabic = isArabic
        };
        return View(model);
    }



    [HttpGet]
    public IActionResult DrawPrizeOld()
    {
        var culture = System.Globalization.CultureInfo.CurrentUICulture;
        var isArabic = culture.TwoLetterISOLanguageName == "ar";

        // مثال: احصل على الأسماء من قاعدة البيانات أو أي مصدر
        var names = new List<string>();
        for (int i = 1; i <= 100; i++)
            names.Add(isArabic
                ? $"المشارك {i}"      // أو اسحب أسماء حقيقية 
                : $"Participant {i}");

        var model = new PrizeDrawViewModel
        {
            Names = names,
            IsArabic = isArabic
        };
        return View(model);
    }



    [HttpGet]
    [Authorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Success(string token)
    {

        var sessionToken = HttpContext.Session.GetString(RatingTokenSessionKey);
        if (string.IsNullOrEmpty(token) || token != sessionToken)
        {
            // إذا لم يتطابق → أعد التوجيه..
            return RedirectToAction("Index");
        }

        HttpContext.Session.Remove(RatingTokenSessionKey);


        var firstName = User.FindFirst(ClaimTypes.Name)?.Value ?? "";
        var phoneNumber = User.FindFirst("PhoneNumber")?.Value
                       ?? HttpContext.Session.GetString("PhoneNumber")
                       ?? "";

        var model = new RatingSuccessViewModel
        {
            FirstName = firstName,
            PhoneNumber = phoneNumber
        };
        return View(model);
    }

    [Authorize]
    [HttpGet]
    public IActionResult Index(int? districtId = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var token = Guid.NewGuid().ToString();
        HttpContext.Session.SetString(RatingTokenSessionKey, token);


        var model = new SubmitBulkRatingsViewModel
        {
            UserId = userId,
            CityId = 4, // الطائف
            DistrictId = districtId ?? 0,
            SuccessToken = token
        };

        return View(model);
    }
}