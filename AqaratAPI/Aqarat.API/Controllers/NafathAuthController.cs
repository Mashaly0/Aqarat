using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Aqarat.API.Controllers
{
    [Route("api/nafath")]
    [ApiController]
    [Authorize]
    public class NafathAuthController : ControllerBase
    {
        private readonly INafathAuthService _nafathAuthService;
        private readonly UserManager<ApplicationUser> _userManager;

        public NafathAuthController(INafathAuthService nafathAuthService, UserManager<ApplicationUser> userManager)
        {
            _nafathAuthService = nafathAuthService;
            _userManager = userManager;

        }

        [HttpGet("nafath-status")]
        public async Task<IActionResult> GetNafathStatus([FromHeader(Name = "Accept-Language")] string language = "ar")
        {
            // استخرج UserName (الهاتف) من التوكن
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
                return NotFound(new ResponseDto<object>
                {
                    IsSuccess = false,
                    StatusCode = 404,
                    Message = language == "ar" ? "المستخدم غير موجود" : "User not found"
                });

            return Ok(new ResponseDto<object>
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = language == "ar" ? "تم استرجاع حالة نفاذ" : "Nafath status retrieved",
                Data = new
                {
                    IsVerifiedByAbsher = user.IsVerifiedByAbsher
                }
            });
        }


        [HttpPost("create-request")]
        public async Task<IActionResult> CreateRequest([FromBody] NafathRequestDto dto, [FromHeader(Name = "Accept-Language")] string language = "ar")
        {

            // استخرج UserId من التوكن
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            dto.phonenumebr = User.FindFirst(ClaimTypes.MobilePhone)?.Value;

            var result = await _nafathAuthService.CreateRequestAsync(dto, language);
            if (!result.IsSuccess) return BadRequest(result);

            // قراءة قيم transId و random من رد نفاذ
            var data = (System.Text.Json.JsonElement)result.Data!;
            var transId = data.GetProperty("transId").GetString();
            var random = data.GetProperty("random").GetString();

            // تحديث بيانات المستخدم
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.nationalId = dto.nationalId;
                user.transId = transId;
                user.random = random;
                await _userManager.UpdateAsync(user);
            }


            return Ok(result);
         }




        [HttpPost("check-status")]
        public async Task<IActionResult> CheckStatus([FromBody] NafathRequestStatusDto dto, [FromHeader(Name = "Accept-Language")] string language = "ar")
        {

            // استخرج UserId من التوكن
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _nafathAuthService.CheckStatusAsync(dto, language);

            if (!result.IsSuccess) return BadRequest(result);

            var data = (System.Text.Json.JsonElement)result.Data!;
            var status = data.GetProperty("status").GetString();

            if (status == "COMPLETED")
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    user.IsVerifiedByAbsher = true;
                    await _userManager.UpdateAsync(user);
                }
            }
            return Ok(result);
        }

    }
}