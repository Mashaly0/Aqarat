using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.API.Controllers
{
    [ApiController]
    [Route("api/contact")]
    public class ContactController : ControllerBase
    {
        private readonly IContactService _contactService;

        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitContactMessage([FromBody] CreateContactMessageDto dto, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _contactService.CreateContactMessageAsync(dto, language);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }

}
