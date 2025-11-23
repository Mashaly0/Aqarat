using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Aqarat.Domain.Entities;
using Aqarat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Aqarat.Infrastructure.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _dbContext;

        public NotificationService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseDto<object>> DeleteAllNotificationsForUserAsync(string userId, string language)
        {
            var notifications = await _dbContext.Notifications
                .Where(n => n.UserId == userId)
                .ToListAsync();

            if (!notifications.Any())
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoNotificationsFound", language)
                };
            }

            _dbContext.Notifications.RemoveRange(notifications);
            await _dbContext.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("AllNotificationsDeleted", language)
            };
        }


        public async Task<ResponseDto<object>> CreateNotificationAsync(CreateNotificationDto dto, string language)
        {
            var notification = new Notification
            {
                NotificationId = Guid.NewGuid(),
                Title = dto.Title,
                Message = dto.Message,
                UserId = dto.UserId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await _dbContext.Notifications.AddAsync(notification);
            await _dbContext.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("NotificationCreated", language)
            };
        }

        public async Task<ResponseDto<List<NotificationDto>>> GetUserNotificationsAsync(string userId, string language)
        {
            var notifications = await _dbContext.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationDto
                {
                    NotificationId = n.NotificationId,
                    Title = n.Title,
                    Message = n.Message,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();

            return new ResponseDto<List<NotificationDto>>
            {
                IsSuccess = true,
                Data = notifications
            };
        }

        public async Task<ResponseDto<object>> MarkAsReadAsync(Guid notificationId, string language)
        {
            var notification = await _dbContext.Notifications.FindAsync(notificationId);
            if (notification == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NotificationNotFound", language)
                };
            }

            notification.IsRead = true;
            await _dbContext.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("NotificationMarkedRead", language)
            };
        }

        public async Task<ResponseDto<List<NotificationDto>>> GetUnreadNotificationsAsync(string userId, string language)
        {
            var unreadNotifications = await _dbContext.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationDto
                {
                    NotificationId = n.NotificationId,
                    Title = n.Title,
                    Message = n.Message,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();

            return new ResponseDto<List<NotificationDto>>
            {
                IsSuccess = true,
                Data = unreadNotifications
            };
        }

        public async Task<ResponseDto<object>> MarkAllAsReadAsync(string userId, string language)
        {
            var notifications = await _dbContext.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }

            await _dbContext.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("AllNotificationsMarkedRead", language)
            };
        }

        public async Task<ResponseDto<object>> DeleteNotificationAsync(Guid notificationId, string language)
        {
            var notification = await _dbContext.Notifications.FindAsync(notificationId);
            if (notification == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NotificationNotFound", language)
                };
            }

            _dbContext.Notifications.Remove(notification);
            await _dbContext.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("NotificationDeleted", language)
            };
        }
    }




}