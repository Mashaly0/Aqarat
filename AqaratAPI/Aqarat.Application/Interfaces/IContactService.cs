using Aqarat.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.Interfaces
{
    public interface IContactService
    {
        Task<ResponseDto<object>> CreateContactMessageAsync(CreateContactMessageDto dto, string language);
    }

}
