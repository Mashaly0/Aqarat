using Aqarat.Web.DTOs;
using Aqarat.Web.Services.Sessions;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.Controllers
{
    public class ContactUsController : Controller
    {
        private readonly AuthSessionManager _authSessionManager;

        public ContactUsController(AuthSessionManager authSessionManager)
        {
            _authSessionManager = authSessionManager;
        }

        [HttpGet]
        public IActionResult Index()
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
