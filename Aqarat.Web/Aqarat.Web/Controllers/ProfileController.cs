using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.Controllers
{
    public class ProfileController : BaseController

    {
        public ProfileController(IAppService appService)
            :base(appService) { }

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

        public IActionResult ManageProperty()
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

        public IActionResult ManagePropertyRequest()
        {
            // اجلب UserId من الجلسة (Session)
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                // لو الجلسة غير موجودة، يمكن إعادة التوجيه لتسجيل الدخول
                return RedirectToAction("Login", "Account", new { showLoginMessage = true });
            }
            return View();
            ViewData["ActivePage"] = "ManagePropertyRequest";
            return View();
        }

        public IActionResult ManageAdvertisement()
        {
            // اجلب UserId من الجلسة (Session)
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                // لو الجلسة غير موجودة، يمكن إعادة التوجيه لتسجيل الدخول
                return RedirectToAction("Login", "Account", new { showLoginMessage = true });
            }
            return View();
            ViewData["ActivePage"] = "ManageAdvertisement";
            return View();
        }

        public IActionResult ManageInvoice()
        {
            // اجلب UserId من الجلسة (Session)
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                // لو الجلسة غير موجودة، يمكن إعادة التوجيه لتسجيل الدخول
                return RedirectToAction("Login", "Account", new { showLoginMessage = true });
            }
            return View();
            ViewData["ActivePage"] = "ManageInvoice";
            return View();
        }

        public IActionResult ContactUs()
        {
            // اجلب UserId من الجلسة (Session)
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                // لو الجلسة غير موجودة، يمكن إعادة التوجيه لتسجيل الدخول
                return RedirectToAction("Login", "Account", new { showLoginMessage = true });
            }
            return View();
            ViewData["ActivePage"] = "ContactUs";
            return View();
        }



    }
}
