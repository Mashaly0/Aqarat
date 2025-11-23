using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aqarat.Web.Attributes
{
    public class RequireAbsherVerifiedAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            // 1️⃣ تحقق من تسجيل الدخول
            if (user?.Identity?.IsAuthenticated != true)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // 2️⃣ استخرج القيمة من Session
            var isVerified = context.HttpContext.Session.GetString("IsVerifiedByAbsher");

            if (string.IsNullOrEmpty(isVerified) || isVerified != "True")
            {
                // 🚦 إعادة توجيه إلى صفحة التوثيق
                context.Result = new RedirectToActionResult("Index", "Nafath", null);
            }
        }
    }
}