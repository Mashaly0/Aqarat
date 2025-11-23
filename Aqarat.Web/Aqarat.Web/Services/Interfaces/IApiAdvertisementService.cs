using Aqarat.Web.DTOs;

namespace Aqarat.Web.Services.Interfaces
{
    public interface IApiAdvertisementService
    {
        Task<ResponseDto<object>> CreateAdvertisementAsync(CreateAdvertisementDto model);
        Task<ResponseDto<List<AdvertisementStatusDto>>> GetUserApprovedAdsAsync(string userId, string language = "en");
        Task<ResponseDto<List<AdvertisementStatusDto>>> GetUserUnderReviewAdsAsync(string userId, string language = "en");
        Task<ResponseDto<List<AdvertisementStatusDto>>> GetUserRejectedAdsAsync(string userId, string language = "en");

        Task<ResponseDto<AdvertisementDto>> GetAdvertisementByIdAsync(long id, string language = "ar");
        Task<ResponseDto<bool>> UpdateAdvertisementAsync(AdvertisementDto model, IFormFile? imageFile);
        Task<ResponseDto<List<AdvertisementDto>>> GetAllAdvertisementsAsync();
    }

}
