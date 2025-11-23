using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.DTOs;
using System.Net.Http.Json;


namespace Aqarat.Web.Services.Implementations
{
    public class ApiHomepageService : IApiHomepageService
    {



        private readonly IBaseApiService _baseApi;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApiHomepageService(IBaseApiService baseApi, IHttpContextAccessor httpContextAccessor)
        {
            _baseApi = baseApi;
            _httpContextAccessor = httpContextAccessor;

        }

        public async Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetPropertyRequestsByStatusAsync(int status, string lang)
        {
            // مثلاً من السيشن
            var userId = _httpContextAccessor.HttpContext.Session.GetString("UserId");

            string endpoint = status switch
            {
                1 => $"/api/propertyrequests/get-approved-property-requests-by-user?userId={userId}",
                0 => $"/api/propertyrequests/get-under-review-property-requests-by-user?userId={userId}",
                2 => $"/api/propertyrequests/get-rejected-property-requests-by-user?userId={userId}",
                _ => "/api/propertyrequests"
            };

            return await _baseApi.GetAsync<List<PropertyRequestSummaryDto>>(endpoint, lang);
        }



        public async Task<ResponseDto<List<FeaturedPartnerDto>>> GetFeaturedPartnersAsync()
        {
            return await _baseApi.GetAsync<List<FeaturedPartnerDto>>("/api/auth/get-latest-featured-commercial-brokers-homepage");
        }


        public async Task<ResponseDto<List<PropertyLiteDto>>> GetFeaturedPropertiesAsync(string lang)
        {
            return await _baseApi.GetAsync<List<PropertyLiteDto>>("/api/properties/get-featured-property-homepage", lang);
        }
        public async Task<ResponseDto<List<AdvertisementDto>>> GetTopAdvertisementsAsync()
        {
            return await _baseApi.GetAsync<List<AdvertisementDto>>("/api/advertisements/get-top-ad-homepage");
        }

        public async Task<ResponseDto<List<AdvertisementDto>>> GetBottomAdvertisementsAsync()
        {
            return await _baseApi.GetAsync<List<AdvertisementDto>>("/api/advertisements/get-bottom-ad-homepage");
        }

        public async Task<ResponseDto<List<PropertyRequestSummaryDto>>> GetPropertyRequestsAsync(string lang)
        {
            return await _baseApi.GetAsync<List<PropertyRequestSummaryDto>>("/api/propertyrequests/get-property-requests-homepage", lang);
        }
    }

}
