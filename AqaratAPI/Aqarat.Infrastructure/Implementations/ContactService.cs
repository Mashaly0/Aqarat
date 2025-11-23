using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Aqarat.Domain.Entities;
using Aqarat.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Infrastructure.Implementations
{
    public class ContactService : IContactService
    {
        private readonly ApplicationDbContext _dbContext;

        public ContactService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseDto<object>> CreateContactMessageAsync(CreateContactMessageDto dto, string language)
        {
            var entity = new ContactMessage
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                ContactPhoneNumber = dto.ContactPhoneNumber,
                MessageType = dto.MessageType,
                MessageBody = dto.MessageBody,
                UserId = dto.UserId,
                CreatedAt = DateTime.UtcNow
            };

            await _dbContext.ContactMessages.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("ContactMessageReceived", language)
            };
        }
    }

}
