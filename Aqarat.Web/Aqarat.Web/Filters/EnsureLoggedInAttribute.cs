using Aqarat.Web.Services.Sessions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aqarat.Web.Filters
{
    public class EnsureLoggedInAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var authSessionManager = context.HttpContext.RequestServices.GetService<AuthSessionManager>()!;
            var session = authSessionManager.Get();

            if (session == null || string.IsNullOrEmpty(session.UserId))
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { showLoginMessage = true });
            }
        }

    }
}
