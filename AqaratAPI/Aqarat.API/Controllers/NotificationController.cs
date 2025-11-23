using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.API.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateNotification(
            [FromBody] CreateNotificationDto dto,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var response = await _notificationService.CreateNotificationAsync(dto, language);
            return Ok(response);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserNotifications(
            string userId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var response = await _notificationService.GetUserNotificationsAsync(userId, language);
            return Ok(response);
        }

        [HttpGet("unread/{userId}")]
        public async Task<IActionResult> GetUnreadNotifications(
            string userId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var response = await _notificationService.GetUnreadNotificationsAsync(userId, language);
            return Ok(response);
        }

        [HttpPost("markasread/{notificationId}")]
        public async Task<IActionResult> MarkAsRead(
            Guid notificationId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var response = await _notificationService.MarkAsReadAsync(notificationId, language);
            return Ok(response);
        }

        [HttpPost("markallread/{userId}")]
        public async Task<IActionResult> MarkAllAsRead(
            string userId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var response = await _notificationService.MarkAllAsReadAsync(userId, language);
            return Ok(response);
        }

        [HttpDelete("{notificationId}")]
        public async Task<IActionResult> DeleteNotification(
            Guid notificationId,
            [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var response = await _notificationService.DeleteNotificationAsync(notificationId, language);
            return Ok(response);
        }


        [HttpDelete("delete-all/{userId}")]
        public async Task<IActionResult> DeleteAllNotifications(string userId, [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _notificationService.DeleteAllNotificationsForUserAsync(userId, language);
            if (!result.IsSuccess) return BadRequest(result);

            return Ok(result);
        }



    }




}
