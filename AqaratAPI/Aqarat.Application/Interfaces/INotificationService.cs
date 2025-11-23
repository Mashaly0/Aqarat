using Aqarat.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;

namespace Aqarat.Application.Interfaces
{
    public interface INotificationService
    {
        Task<ResponseDto<object>> CreateNotificationAsync(CreateNotificationDto dto, string language);
        Task<ResponseDto<List<NotificationDto>>> GetUserNotificationsAsync(string userId, string language);
        Task<ResponseDto<object>> MarkAsReadAsync(Guid notificationId, string language);
        Task<ResponseDto<List<NotificationDto>>> GetUnreadNotificationsAsync(string userId, string language);
        Task<ResponseDto<object>> MarkAllAsReadAsync(string userId, string language);
        Task<ResponseDto<object>> DeleteNotificationAsync(Guid notificationId, string language);
        Task<ResponseDto<object>> DeleteAllNotificationsForUserAsync(string userId, string language);

    }



}
