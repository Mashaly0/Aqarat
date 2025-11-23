using Aqarat.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.Web.Controllers
{
    public class MessageController : Controller
    {
        [HttpGet]
        public IActionResult Show(string? title, string? message)
        {
            var vm = new MessageViewModel
            {
                Title = string.IsNullOrWhiteSpace(title) ? "طلبك قيد المراجعة الأن" : title,
                Message = string.IsNullOrWhiteSpace(message) ? "تم إستلام طلبك بنجاح وهو قيد المراجعة الأن." : message
            };

            return View(vm);
        }
    }
}
