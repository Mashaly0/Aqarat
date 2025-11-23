using Aqarat.Web.DTOs;
using Aqarat.Web.Helpers;
using Aqarat.Web.Services.Interfaces;

namespace Aqarat.Web.Services.Implementations
{
    public class ApiPropertyRequestService : IApiPropertyRequestService
    {
        private readonly IBaseApiService _baseApiService;

        public ApiPropertyRequestService(IBaseApiService baseApiService)
        {
            _baseApiService = baseApiService;
        }

        public async Task<ResponseDto<PropertyRequestDto>> GetPropertyRequestDetailsByIdAsync(long id, string language)
        {
            var endpoint = string.Format(ApiEndpoints.GetPropertyRequestById, id, language);
            return await _baseApiService.GetAsync<PropertyRequestDto>(endpoint);
        }

        public async Task<ResponseDto<object>> CreatePropertyRequestAsync(CreatePropertyRequestDto model)
        {
            return await _baseApiService.PostAsync<CreatePropertyRequestDto, object>(
                ApiEndpoints.CreatePropertyRequest, model
            );
        }

        public async Task<ResponseDto<PropertyRequestDto>> GetPropertyRequestByIdAsync(long id)
        {
            var endpoint = string.Format(ApiEndpoints.GetPropertyRequestById, id);
            return await _baseApiService.GetAsync<PropertyRequestDto>(endpoint);
        }


        public async Task<ResponseDto<PropertyRequestDto>> EditPropertyRequestAsync(PropertyRequestDto dto)
        {
            return await _baseApiService.PutAsync<PropertyRequestDto, PropertyRequestDto>(
                ApiEndpoints.EditPropertyRequest, dto);
        }



    }

}
