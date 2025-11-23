using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;

namespace Aqarat.Application.Interfaces
{
    public interface ISmsService
    {
        Task<ResponseDto<object>> SendSmsAsync(string phoneNumber, string message, string language);
    }
}
