using Aqarat.Application.DTOs;

namespace Aqarat.Application.Interfaces
{
    using Aqarat.Domain.Entities;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Aqarat.Application.DTOs;

    public interface IPropertyRequestService
    {
        Task<ResponseDto<PropertyRequestDto>> GetRequestDtoByIdAsync(long requestId, string language);
        Task<ResponseDto<PropertyRequestDto>> EditRequestAsync(PropertyRequestDto dto);
        Task<ResponseDto<int>> GetPropertyRequestPriceAsync();
        Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetPropertyRequestsByUserAndStatusAsync(string userId, byte status, string language);
        Task<ResponseDto<PropertyRequestDetailsDto>> GetRequestDetailsAsync(long requestId, string language);
        Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetAllPropertyRequestsForHomepageAsync(string language);
        Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetPropertyRequestsForHomepageAsync(string language);
        Task<ResponseDto<PropertyRequestDto>> CreateRequestAsync(CreatePropertyRequestDto requestDto);
        Task<ResponseDto<object>> CreateResponseAsync(CreateResponseDto responseDto);
        Task<ResponseDto<List<PropertyRequestDto>>> GetUserRequestsAsync(string userId, string language);
        Task<ResponseDto<List<PropertyRequestResponseDto>>> GetRequestResponsesAsync(long requestId, string language);
        Task<ResponseDto<List<PropertyRequestDto>>> GetAllRequestsAsync(string language);
        Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetPropertyRequestsSummaryAsync(string language);

    }
}



