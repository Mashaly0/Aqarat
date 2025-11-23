using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DistrictRatingController : ControllerBase
    {
        private readonly IDistrictRatingService _ratingService;

        public DistrictRatingController(IDistrictRatingService ratingService)
        {
            _ratingService = ratingService;
        }


        /// <summary>
        /// إعادة جميع الأعضاء المسجلين (الاسم الأول، الاسم الأخير، رقم الجوال).
        /// </summary>
        [HttpGet("registered-members")]
        public async Task<IActionResult> GetRegisteredMembers()
        {
            var result = await _ratingService.GetRegisteredMembersAsync();
            return Ok(result);
        }

        /// <summary>
        /// إعادة الأعضاء الذين قاموا بالتصويت (موجودين في جدول DistrictRatingsMVP).
        /// </summary>
        [HttpGet("voted-members")]
        public async Task<IActionResult> GetVotedMembers()
        {
            var result = await _ratingService.GetVotedMembersAsync();
            return Ok(result);
        }



        [HttpPost("submit-bulk")]
        public async Task<IActionResult> SubmitBulkRatings(
        [FromBody] BulkDistrictRatingDto dto,
        [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            if (string.IsNullOrEmpty(dto.UserId) || dto.Ratings == null || !dto.Ratings.Any())
            {
                return BadRequest(new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("MissingUserOrRatings", language)
                });
            }

            var result = await _ratingService.SubmitBulkRatingsAsync(dto, language);
            return Ok(result);
        }


        /// <summary>
        /// إرسال تقييم مستخدم لمعيار معيّن داخل حي معيّن.
        /// </summary>
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitRating([FromBody] CreateDistrictRatingDto dto, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            if (string.IsNullOrEmpty(dto.UserId))
                return BadRequest("UserId is required.");

            var result = await _ratingService.SubmitRatingAsync(dto.UserId, dto);
            return Ok(result);
        }

        /// <summary>
        /// إحضار ملخص التقييمات لمعايير حي معيّن.
        /// </summary>
        [HttpGet("{districtId}/criteria")]
        public async Task<IActionResult> GetDistrictRatings(int districtId, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _ratingService.GetDistrictRatingsAsync(districtId, language);
            return Ok(result);
        }

        /// <summary>
        /// إحضار التقييم العام (من 1 إلى 5) لجميع المستخدمين لحي معيّن.
        /// </summary>
        [HttpGet("{districtId}/overall")]
        public async Task<IActionResult> GetDistrictOverallRating(int districtId)
        {
            var result = await _ratingService.GetDistrictOverallRatingAsync(districtId);
            return Ok(result);
        }
    }
}