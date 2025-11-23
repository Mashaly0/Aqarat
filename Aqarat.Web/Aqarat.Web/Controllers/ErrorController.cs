using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace Aqarat.Web.Controllers
{
    [Route("Error")]
    public class ErrorController : Controller
    {
        // /Error                ← كل الاستثناءات
        [Route("")]
        public async Task<IActionResult> HandleError()
        {
            // معلومات إضافية لو أردت تسجيلها…
            var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync();
            // ممرر للـ View
            ViewBag.Message = "حدث خطأ غير متوقع، سنعمل على إصلاحه…";
            return View("Error");
        }

        // /Error/{code:int}     ← 404 ،401 ،403 …
        [Route("{code:int}")]
        public IActionResult HandleStatusCode(int code)
        {
            ViewBag.StatusCode = code;
            ViewBag.Message = code switch
            {
                404 => "الصفحة غير موجودة",
                401 => "غير مصرح لك – الرجاء تسجيل الدخول",
                403 => "لا تملك صلاحيات الوصول",
                _ => "عذرًا، حدث خطأ"
            };
            return View("Error");
        }
    }
}
