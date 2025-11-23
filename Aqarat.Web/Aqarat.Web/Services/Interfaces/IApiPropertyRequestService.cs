using Aqarat.Web.DTOs;

namespace Aqarat.Web.Services.Interfaces
{
    public interface IApiPropertyRequestService
    {
        Task<ResponseDto<PropertyRequestDto>> GetPropertyRequestDetailsByIdAsync(long id, string language);
        Task<ResponseDto<object>> CreatePropertyRequestAsync(CreatePropertyRequestDto model);
        Task<ResponseDto<PropertyRequestDto>> GetPropertyRequestByIdAsync(long id);
        Task<ResponseDto<PropertyRequestDto>> EditPropertyRequestAsync(PropertyRequestDto dto);

    }

}
