using Aqarat.Application.DTOs;
using Aqarat.Application.DTOs.WebDashboard;
using Aqarat.Application.Interfaces;
using Aqarat.Domain.Enums;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Aqarat.API.Controllers
{
    [Route("api/reviews")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    // [Authorize(Roles = "Admin")] // فعّلها إذا لازم
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpPost("{resourceType}/{resourceId}/submit")]
        public async Task<IActionResult> Submit(string resourceType, string resourceId, [FromBody] ReviewRequestDto dto, [FromHeader(Name = "Accept-Language")] string language = "ar")
        {
            if (!Enum.TryParse<ReviewResourceType>(resourceType, true, out var type))
                return BadRequest(new { message = "Unsupported resource type." });

            var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
            var res = await _reviewService.SubmitAsync(type, resourceId, actorId, dto?.Reason, language);
            return res.IsSuccess ? Ok(res) : StatusCode(res.StatusCode ?? 400, res);
        }

        [HttpPost("{resourceType}/{resourceId}/approve")]
        public async Task<IActionResult> Approve(string resourceType, string resourceId, [FromBody] ReviewRequestDto dto, [FromHeader(Name = "Accept-Language")] string language = "ar")
        {
            if (!Enum.TryParse<ReviewResourceType>(resourceType, true, out var type))
                return BadRequest(new { message = "Unsupported resource type." });

            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var res = await _reviewService.ApproveAsync(type, resourceId, adminId, dto?.Reason, language);
            return res.IsSuccess ? Ok(res) : StatusCode(res.StatusCode ?? 400, res);
        }

        [HttpPost("{resourceType}/{resourceId}/reject")]
        public async Task<IActionResult> Reject(string resourceType, string resourceId, [FromBody] ReviewRequestDto dto, [FromHeader(Name = "Accept-Language")] string language = "ar")
        {
            if (!Enum.TryParse<ReviewResourceType>(resourceType, true, out var type))
                return BadRequest(new { message = "Unsupported resource type." });

            if (string.IsNullOrWhiteSpace(dto?.Reason))
                return BadRequest(new { message = language.StartsWith("ar") ? "سبب الرفض مطلوب." : "Rejection reason is required." });

            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var res = await _reviewService.RejectAsync(type, resourceId, adminId, dto.Reason!, language);
            return res.IsSuccess ? Ok(res) : StatusCode(res.StatusCode ?? 400, res);
        }

        [HttpGet("{resourceType}/{resourceId}/history")]
        public async Task<IActionResult> History(string resourceType, string resourceId)
        {
            if (!Enum.TryParse<ReviewResourceType>(resourceType, true, out var type))
                return BadRequest(new { message = "Unsupported resource type." });

            var res = await _reviewService.GetHistoryAsync(type, resourceId);
            return res.IsSuccess ? Ok(res) : StatusCode(res.StatusCode ?? 400, res);
        }
    }
}
