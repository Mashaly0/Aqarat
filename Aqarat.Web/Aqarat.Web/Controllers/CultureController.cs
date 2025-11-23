using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Globalization;
public class CultureController : Controller
{
    [HttpGet]
    public IActionResult SetLanguage(string culture)
    {
        if (HttpContext.Request.Cookies["LoggedinLanguage"] != null)
            HttpContext.Response.Cookies.Delete("LoggedinLanguage");

        HttpContext.Response.Cookies.Append("LoggedinLanguage", culture, new CookieOptions
        {
            Expires = DateTime.Now.AddYears(1)
        });
        var _culture = new CultureInfo(culture)
        {
            DateTimeFormat = { ShortDatePattern = "dd/MM/yyyy" }
        };
        System.Threading.Thread.CurrentThread.CurrentCulture =
        System.Threading.Thread.CurrentThread.CurrentUICulture = _culture;

        var referer = Request.Headers["Referer"].ToString();
        return Redirect(referer ?? "/");
    }
}