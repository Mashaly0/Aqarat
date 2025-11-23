using Aqarat.Web.DTOs;
using Aqarat.Web.Services.Sessions;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.ViewComponents.ProfileViewComponents
{
    public class ContactUsViewComponent : ViewComponent
    {
        private readonly AuthSessionManager _authSessionManager;
        public ContactUsViewComponent(AuthSessionManager authSessionManager)
        {
            _authSessionManager = authSessionManager;
        }

        public IViewComponentResult Invoke()
        {
            var session = _authSessionManager.Get();
            var userId = session?.UserId ?? "";

            var dto = new ContactUsDto
            {
                UserId = userId
            };

            return View(dto);

        }
    }
}