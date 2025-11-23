
using System;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Aqarat.Domain.Entities;
using Aqarat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Aqarat.Infrastructure.Implementations
{
    public class ContactLogService : IContactLogService
    {
        private readonly ApplicationDbContext _context;

        public ContactLogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseDto<object>> LogContactActivityAsync(ContactLogRequestDto dto, string language)
        {
            ApplicationUser? owner = null;
            string? contact = null;
            byte sourceType = 0;

            // تحقّق أولي من وجود أي مصدر صالح
            if ((!dto.PropertyId.HasValue || dto.PropertyId.Value <= 0) &&
                (!dto.PropertyRequestId.HasValue || dto.PropertyRequestId.Value <= 0))
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("InvalidContactSource", language)
                };
            }

            if (dto.PropertyId.HasValue && dto.PropertyId.Value > 0)
            {
                var property = await _context.Properties
                    .Include(p => p.BusinessOwner)
                    .FirstOrDefaultAsync(p => p.Id == dto.PropertyId.Value);

                if (property == null || property.BusinessOwner == null)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = LocalizationHelper.GetLocalizedMessage("PropertyNotFound", language)
                    };
                }

                owner = property.BusinessOwner;
                contact = dto.ContactMethod == 1 ? owner.WhatsAppNumber : owner.ContactPhoneNumber;
                sourceType = 1;
            }
            else if (dto.PropertyRequestId.HasValue && dto.PropertyRequestId.Value > 0)
            {
                var request = await _context.PropertyRequests
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(r => r.Id == dto.PropertyRequestId.Value);

                if (request == null || request.User == null)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = LocalizationHelper.GetLocalizedMessage("RequestNotFound", language)
                    };
                }

                owner = request.User;
                contact = dto.ContactMethod == 1 ? request.WhatsAppNumber : request.ContactPhoneNumber;
                sourceType = 2;
            }

            if (owner == null || string.IsNullOrWhiteSpace(contact))
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("ContactNotAvailable", language)
                };
            }

            var log = new ContactLog
            {
                UserId = dto.UserId,
                PropertyId = dto.PropertyId,
                PropertyRequestId = dto.PropertyRequestId,
                BusinessOwnerId = owner.Id,
                ContactMethod = dto.ContactMethod,
                ContactPlatform = dto.ContactPlatform,
                SourceType = sourceType,
                CreatedAt = DateTime.UtcNow
            };

            _context.ContactLogs.Add(log);
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("ContactLogged", language),
                Data = new
                {
                    Contact = contact
                }
            };
        }



    }
}