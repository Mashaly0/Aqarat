using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Aqarat.Infrastructure.Implementations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;




namespace Aqarat.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("block-user")]
        public async Task<IActionResult> BlockUser(
        [FromBody] BlockUserDto dto,
        [FromHeader(Name = "Accept-Language")] string language = "ar")
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                return BadRequest(new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "Invalid input."
                });
            }

            var result = await _authService.BlockUserAsync(dto.PhoneNumber, dto.Reason, language);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPost("lock-status")]
        public async Task<IActionResult> GetLockStatus(
            [FromBody] UnblockUserDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "ar")
        {
            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                return BadRequest(new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "Invalid input."
                });
            }

            var result = await _authService.GetLockStatusAsync(dto.PhoneNumber, language);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        [HttpPost("unblock-user")]
        public async Task<IActionResult> UnblockUser(
            [FromBody] UnblockUserDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "ar")
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                return BadRequest(new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "Invalid input."
                });
            }

            var result = await _authService.UnblockUserAsync(dto.PhoneNumber, language);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRoleToUser([FromBody] AssignRoleDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.UserIdentifier) || dto.UserTypeId == null)
                return BadRequest("Invalid input.");

            await _authService.AssignUserToRoleAsync(dto.UserIdentifier, dto.UserTypeId);

            return NoContent(); // 204 Success with no content
        }


        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost("ensure-qr-code")]
        public async Task<IActionResult> EnsureQrCodeForUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _authService.EnsureQrCodeExistsAsync(userId);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }



        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("get-qr-code")]
        public async Task<IActionResult> GetQrCodeForCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _authService.GetQrCodeByUserIdAsync(userId);
            if (!result.IsSuccess) return NotFound(result);

            return Ok(result); // سيتم إرجاع QrCodeUrl داخل Data
        }



        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost("delete-account")]
        public async Task<IActionResult> DeleteAccount(
            [FromBody] DeleteUserDto dto,
            [FromHeader(Name = "Accept-Language")] string lang = "ar")
        {
            var actorUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(actorUserId)) return Unauthorized();

            if (dto == null || string.IsNullOrWhiteSpace(dto.UserName))
                return BadRequest(new { isSuccess = false, message = "UserName مطلوب" });

            var result = await _authService.DeleteAccountAsync(dto.UserName, lang);
            if (!result.IsSuccess) return BadRequest(result);

            return Ok(result);
        }


        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost("request-phone-change-otp")]
        public async Task<IActionResult> RequestPhoneChangeOtp([FromBody] ChangePhoneRequestDto dto, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"[DEBUG] Claim: {claim.Type} = {claim.Value}");
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var result = await _authService.RequestPhoneChangeOtpAsync(userId, dto.NewPhoneNumber, language);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost("confirm-phone-change")]
        public async Task<IActionResult> ConfirmPhoneChange([FromBody] ConfirmPhoneChangeDto dto, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var result = await _authService.ConfirmPhoneChangeAsync(userId, dto, language);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost("update-profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _authService.UpdateUserProfileAsync(userId, dto, language);
            if (!result.IsSuccess) return BadRequest(result);

            return Ok(result);
        }


        [HttpGet("get-all-featured-commercial-brokers-homepage")]
        public async Task<IActionResult> GetAllFeaturedBrokers()
        {
            var result = await _authService.GetAllFeaturedBrokersAsync();
            return Ok(result);
        }

        [HttpGet("get-latest-featured-commercial-brokers-homepage")]
        public async Task<IActionResult> GetLatestFeaturedBrokers()
        {
            var result = await _authService.GetLatestFeaturedBrokersAsync();
            return Ok(result);
        }


        [HttpPost("register-step1")]
        public async Task<IActionResult> RegisterStepOne([FromBody] RegisterStepOneDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterStepOneAsync(dto, language);
            if (!result.IsSuccess) return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("register-step2")]
        [Consumes("multipart/form-data")] // So Swagger & ASP.NET know we accept form-data
        public async Task<IActionResult> RegisterStepTwo([FromForm] RegisterStepTwoDto dto,
            IFormFile? commercialRegistrationDocument,
            IFormFile? businessLogo,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _authService.RegisterStepTwoAsync(dto, commercialRegistrationDocument, businessLogo, language);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);

        }

        [HttpPost("register-step3")]
        public async Task<IActionResult> RegisterStepThree(
            [FromBody] RegisterStepThreeDto model,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _authService.RegisterStepThreeAsync(model, language);
            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode ?? 400, result);
            }

            return Ok(result);
        }


        [HttpGet("check-phone")]
        public async Task<IActionResult> CheckPhone([FromQuery] string phoneNumber,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _authService.CheckPhoneAsync(phoneNumber, language);
            // If you want different HTTP statuses, you could do conditionals here.
            return Ok(result);
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _authService.LoginAsync(loginDto, language);
            if (!result.IsSuccess) return Unauthorized(result);

            return Ok(result);
        }

        [HttpPost("generate-otp")]
        public async Task<IActionResult> GenerateOtp([FromBody] GenerateOtpDto generateOtpDto, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.GenerateOtpAsync(generateOtpDto.PhoneNumber, language);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpVerificationDto otpVerificationDto, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _authService.VerifyOtpAsync(otpVerificationDto, language);
            if (!result.IsSuccess) return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto forgotPasswordDto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _authService.ForgotPasswordAsync(forgotPasswordDto, language);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _authService.ResetPasswordAsync(resetPasswordDto, language);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto refreshTokenDto, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _authService.RefreshTokenAsync(refreshTokenDto.RefreshToken, language);
            if (!result.IsSuccess)
            {
                return Unauthorized(result);
            }
            return Ok(result);
        }

        // DTO for refresh token request
        public class RefreshTokenDto
        {
            public string RefreshToken { get; set; }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return Unauthorized();

            var result = await _authService.LogoutAsync(userId, language);
            if (!result.IsSuccess) return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("get-fal-licenses")]
        public async Task<IActionResult> GetFALLicenses(
        [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _authService.GetFALLicensesAsync(language);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }


    }
}