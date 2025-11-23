using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.Helpers
{
    public static class NavigationHelper
    {
        /// <summary>
        /// إرجاع رابط رجوع آمن (محلي فقط) بالاعتماد على:
        /// 1) returnUrl (إن وُجد وصالح)
        /// 2) Referer (إن وُجد وصالح)
        /// 3) QueryString: returnUrl (إن وُجد وصالح)
        /// 4) fallback (أو "~/")
        /// </summary>
        public static string GetSafeReturnUrl(this Controller controller, string? returnUrl, string? fallback = null)
        {
            var url = controller.Url;
            var http = controller.HttpContext;

            // Fallback افتراضي
            var fb = !string.IsNullOrWhiteSpace(fallback) ? fallback! : url.Content("~/");

            // 1) from arg
            if (!string.IsNullOrWhiteSpace(returnUrl) && url.IsLocalUrl(returnUrl))
                return returnUrl;

            // 2) from Referer
            var referrer = http.Request.Headers["Referer"].ToString();
            if (!string.IsNullOrWhiteSpace(referrer) && url.IsLocalUrl(referrer))
                return referrer;

            // 3) from QueryString
            var qsReturn = http.Request.Query["returnUrl"].ToString();
            if (!string.IsNullOrWhiteSpace(qsReturn) && url.IsLocalUrl(qsReturn))
                return qsReturn;

            // 4) fallback
            return fb;
        }

        /// <summary>
        /// نسخة عامة إن احتجتها خارج الـ Controller (تمرير HttpContext و IUrlHelper).
        /// </summary>
        public static string GetSafeReturnUrl(HttpContext http, IUrlHelper url, string? returnUrl, string? fallback = null)
        {
            var fb = !string.IsNullOrWhiteSpace(fallback) ? fallback! : url.Content("~/");

            if (!string.IsNullOrWhiteSpace(returnUrl) && url.IsLocalUrl(returnUrl))
                return returnUrl;

            var referrer = http.Request.Headers["Referer"].ToString();
            if (!string.IsNullOrWhiteSpace(referrer) && url.IsLocalUrl(referrer))
                return referrer;

            var qsReturn = http.Request.Query["returnUrl"].ToString();
            if (!string.IsNullOrWhiteSpace(qsReturn) && url.IsLocalUrl(qsReturn))
                return qsReturn;

            return fb;
        }
    }
}