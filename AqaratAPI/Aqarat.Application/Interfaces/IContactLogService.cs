
using System.Threading.Tasks;
using Aqarat.Application.DTOs;

namespace Aqarat.Application.Interfaces
{
    public interface IContactLogService
    {
        Task<ResponseDto<object>> LogContactActivityAsync(ContactLogRequestDto dto, string language);
    }
}