using Aqarat.Web.DTOs;

namespace Aqarat.Web.Services.Interfaces
{
    public interface IApiHomepageService
    {
        Task<ResponseDto<List<PropertyLiteDto>>> GetFeaturedPropertiesAsync(string lang);
        Task<ResponseDto<List<AdvertisementDto>>> GetTopAdvertisementsAsync();
        Task<ResponseDto<List<AdvertisementDto>>> GetBottomAdvertisementsAsync();
        Task<ResponseDto<List<FeaturedPartnerDto>>> GetFeaturedPartnersAsync();
        Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetPropertyRequestsAsync(string lang);
        Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetPropertyRequestsByStatusAsync(int status, string lang);


    }

}
