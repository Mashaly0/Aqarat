using Aqarat.Web.DTOs;
using Aqarat.Web.DTOs.Dashboard;
using Aqarat.Web.Helpers;
using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.ViewModels;
using System.Net.Http;

namespace Aqarat.Web.Services.Implementations
{
    public class PropertyApiService : IApiPropertyService
    {
        private readonly IBaseApiService _baseApiService;

        public PropertyApiService(IBaseApiService baseApiService)
        {
            _baseApiService = baseApiService;
        }



        // Approved (active + status=1)
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetPropertiesByUserIdAsync(string userId, string language)
        {
            var url = $"/api/properties/by-user/{userId}";
            return await _baseApiService.GetAsync<List<PropertyLiteDto>>(url);
        }

        // Pending (status=0)
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetUnderReviewPropertiesByUserIdAsync(string userId, string language)
        {
            var url = $"/api/properties/get-under-review-by-user/{userId}";
            return await _baseApiService.GetAsync<List<PropertyLiteDto>>(url);
        }

        // Rejected (status=2)
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetRejectedPropertiesByUserIdAsync(string userId, string language)
        {
            var url = $"/api/properties/get-rejected-by-user/{userId}";
            return await _baseApiService.GetAsync<List<PropertyLiteDto>>(url);
        }

        // Draft
        public async Task<ResponseDto<List<PropertyLiteDto>>> GetDraftPropertiesByUserIdAsync(string userId, string language)
        {
            var url = $"/api/properties/get-draft-by-user/{userId}";
            return await _baseApiService.GetAsync<List<PropertyLiteDto>>(url);
        }



        public async Task<ResponseDto<BusinessOwnerInfoDto>> GetBusinessOwnerInfoAsync(string userId, string lang)
        {
            var endpoint = string.Format(ApiEndpoints.GetBusinessOwnerInfo, userId, lang);
            return await _baseApiService.GetAsync<BusinessOwnerInfoDto>(endpoint);
        }

        public async Task<ResponseDto<List<PropertyLiteDto>>> GetPropertiesAsync(PropertyFilterViewModel filters, string language)
        {
            var query = QueryStringHelper.Build(filters); // تفصيل الطريقة أدناه
            var url = $"/api/properties/GetAllPropertiesP{query}";

            return await _baseApiService.GetAsync<List<PropertyLiteDto>>(url);
        }


        public async Task<ResponseDto<PropertyDetailsDto>> GetPropertyDetailsAsync(long id, string language)
        {
            // ننشئ الـ endpoint مع لغة المستخدم كـ query-string
            var endpoint = string.Format(ApiEndpoints.GetPropertyDetails, id, language);
            return await _baseApiService.GetAsync<PropertyDetailsDto>(endpoint);
        }


        public async Task<ResponseDto<object>> CreateStepOneAsync(CreatePropertyStepOneViewModel model)
        {
            return await _baseApiService.PostAsync<CreatePropertyStepOneViewModel, object>(ApiEndpoints.CreatePropertyStepOne, model);
        }

        public async Task<ResponseDto<object>> CreateStepThreeAsync(AddPropertyStepThreeDto model)
        {
            return await _baseApiService.PostAsync<AddPropertyStepThreeDto, object>(
                ApiEndpoints.CreatePropertyStepThree, model
            );
        }

        public async Task<ResponseDto<object>> CreateStepFourAsync(AddPropertyStepFourDto model)
        {
            return await _baseApiService.PostAsync<AddPropertyStepFourDto, object>(
                ApiEndpoints.CreatePropertyStepFour, model
            );
        }

        public async Task<ResponseDto<object>> CreateStepFiveAsync(AddPropertyStepFiveDto model)
        {
            return await _baseApiService.PostAsync<AddPropertyStepFiveDto, object>(
                ApiEndpoints.CreatePropertyStepFive, model
            );
        }

        public async Task<ResponseDto<object>> CreateStepSixAsync(AddPropertyStepSixDto model)
        {
            return await _baseApiService.PostAsync<AddPropertyStepSixDto, object>(
                ApiEndpoints.CreatePropertyStepSix, model
            );
        }

        public async Task<ResponseDto<object>> FinalizePropertyAsync(long propertyId)
        {
            var payload = new { propertyId = propertyId };

            return await _baseApiService.PostAsync<object, object>(
                ApiEndpoints.FinalizePropertyAsync, payload
            );
        }

        public async Task<ResponseDto<FullPropertyDetailsDto>> GetFullDetailsForEditAsync(long propertyId, string lang)
        {
            return await _baseApiService.GetAsync<FullPropertyDetailsDto>(
                string.Format(ApiEndpoints.GetFullPropertyDetailsForEdit, propertyId),
                lang
            );
        }

        public async Task<ResponseDto<object>> EditPropertyAsync(FullPropertyDetailsDto model, string lang)
        {
            return await _baseApiService.PutAsync<FullPropertyDetailsDto, object>(
                ApiEndpoints.EditProperty,
                model,
                lang
            );
        }
    }
}