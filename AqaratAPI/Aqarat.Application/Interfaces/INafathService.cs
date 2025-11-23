using Aqarat.Application.DTOs;
using System.Threading.Tasks;

namespace Aqarat.Application.Interfaces
{
    public interface INafathAuthService
    {
        Task<ResponseDto<object>> CreateRequestAsync(NafathRequestDto dto, string language = "ar");
        Task<ResponseDto<object>> CheckStatusAsync(NafathRequestStatusDto dto, string language = "ar");
    }
}