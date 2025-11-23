using Microsoft.AspNetCore.Mvc;
using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using System.Threading.Tasks;

namespace Aqarat.API.Controllers
{
    [Route("api/contact-log")]
    [ApiController]
    public class ContactLogController : ControllerBase
    {
        private readonly IContactLogService _contactLogService;

        public ContactLogController(IContactLogService contactLogService)
        {
            _contactLogService = contactLogService;
        }

        [HttpPost("log")]
        public async Task<IActionResult> LogContact(
            [FromBody] ContactLogRequestDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _contactLogService.LogContactActivityAsync(dto, language);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}