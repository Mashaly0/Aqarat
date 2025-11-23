using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;

namespace Aqarat.API.Controllers
{
    [Route("api/favorites")]
    [ApiController]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpGet("is-property-favorited")]
        public async Task<IActionResult> IsPropertyFavorited(
            [FromQuery] string userId,
            [FromQuery] long propertyId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var response = await _favoriteService.IsPropertyFavoritedAsync(userId, propertyId, language);
            return Ok(response);
        }


        [HttpPost("toggle")]
        public async Task<IActionResult> ToggleFavorite([FromBody] ToggleFavoriteDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _favoriteService.ToggleFavoriteAsync(dto, language);
            return Ok(result);
        }

        [HttpGet("user-favorites/{userId}")]
        public async Task<IActionResult> GetUserFavorites(
        string userId,
        [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var response = await _favoriteService.GetUserFavoritesAsync(userId, language);
            return StatusCode(response.StatusCode ?? 200, response);
        }

    }
}