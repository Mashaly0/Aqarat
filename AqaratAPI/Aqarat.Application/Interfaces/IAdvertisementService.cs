using Aqarat.Application.DTOs;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Aqarat.Application.Interfaces
{
    public interface IAdvertisementService
    {
        Task<ResponseDto<List<AdvertisementStatusDto>>> GetApprovedAdvertisementsStatusAsync(string userId, string language);
        Task<ResponseDto<List<AdvertisementStatusDto>>> GetUnderReviewAdvertisementsStatusAsync(string userId, string language);
        Task<ResponseDto<List<AdvertisementStatusDto>>> GetRejectedAdvertisementsStatusAsync(string userId, string language);
        Task<ResponseDto<List<AdvertisementDto>>> GetTopAdvertisementsAsync();    // Position = 1
        Task<ResponseDto<List<AdvertisementDto>>> GetBottomAdvertisementsAsync(); // Position = 2
        Task<ResponseDto<AdvertisementDto>> CreateAdvertisementAsync(CreateAdvertisementDto requestDto, IFormFile? imageFile);
        Task<ResponseDto<List<AdvertisementDto>>> GetUserAdvertisementsAsync(string userId);
        Task<ResponseDto<List<AdvertisementDto>>> GetAllAdvertisementsAsync();
        Task<ResponseDto<List<AdvertisementDto>>> GetPendingAdvertisementsAsync();
        Task<ResponseDto<AdvertisementDto>> GetAdvertisementByIdAsync(long id);
        Task<ResponseDto<object>> DeleteAdvertisementAsync(long id);
        Task<ResponseDto<int>> GetAdvertisementPricePerDayAsync();
        Task<ResponseDto<bool>> UpdateAdvertisementAsync(AdvertisementUpdateDto dto, IFormFile? imageFile);

    }
}