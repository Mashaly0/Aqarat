using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Aqarat.API.Controllers
{
    [Route("api/advertisements")]
    [ApiController]
    public class AdvertisementController : ControllerBase
    {
        private readonly IAdvertisementService _advertisementService;
        private readonly ApplicationDbContext _dbContext;

        public AdvertisementController(IAdvertisementService advertisementService, ApplicationDbContext applicationDbContext)
        {
            _advertisementService = advertisementService;
            _dbContext = applicationDbContext;
        }



        [HttpPut("update-ad/{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
       long id,
       [FromForm] AdvertisementUpdateDto dto,
       IFormFile? imageFile,
       [FromHeader(Name = "Accept-Language")] string language = "ar")
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch.");

            var result = await _advertisementService.UpdateAdvertisementAsync(dto, imageFile);
            return StatusCode(result.StatusCode ?? (result.IsSuccess ? 200 : 400), result);
        }






        [HttpGet("get-user-approved-ads")]
        public async Task<IActionResult> GetApprovedStatus(
           [FromQuery] string userId,
           [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _advertisementService.GetApprovedAdvertisementsStatusAsync(userId, language);
            return Ok(result);
        }

        [HttpGet("get-user-under-review-ads")]
        public async Task<IActionResult> GetUnderReviewStatus(
            [FromQuery] string userId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _advertisementService.GetUnderReviewAdvertisementsStatusAsync(userId, language);
            return Ok(result);
        }

        [HttpGet("get-user-rejected-ads")]
        public async Task<IActionResult> GetRejectedStatus(
            [FromQuery] string userId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _advertisementService.GetRejectedAdvertisementsStatusAsync(userId, language);
            return Ok(result);
        }




        [HttpGet("get-top-ad-homepage")]
        public async Task<IActionResult> GetTopAdvertisements()
        {
            var result = await _advertisementService.GetTopAdvertisementsAsync();
            return Ok(result);
        }

        [HttpGet("get-bottom-ad-homepage")]
        public async Task<IActionResult> GetBottomAdvertisements()
        {
            var result = await _advertisementService.GetBottomAdvertisementsAsync();
            return Ok(result);
        }


        [HttpGet("price-per-day")]
        public async Task<IActionResult> GetAdPricePerDay()
        {
            var response = await _advertisementService.GetAdvertisementPricePerDayAsync();
            return StatusCode(response.StatusCode ?? 500, response);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateAdvertisement(
            [FromForm] CreateAdvertisementDto requestDto,
            IFormFile? imageFile,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _advertisementService.CreateAdvertisementAsync(requestDto, imageFile);
            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("get-pending-advertisements")]
        public async Task<IActionResult> GetPendingAdvertisements(
       [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _advertisementService.GetPendingAdvertisementsAsync();
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("get-all-advertisements")]
        public async Task<IActionResult> GetAllAdvertisements(
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _advertisementService.GetAllAdvertisementsAsync();
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdvertisementById(
            long id,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _advertisementService.GetAdvertisementByIdAsync(id);
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdvertisement(long id)
        {
            var result = await _advertisementService.DeleteAdvertisementAsync(id);
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
    }
}