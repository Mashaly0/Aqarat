using Aqarat.Web.DTOs;
using Aqarat.Web.DTOs.Dashboard;
using Aqarat.Web.ViewModels;

namespace Aqarat.Web.Services.Interfaces
{
    public interface IApiPropertyService
    {
        // Approved (by-user)
        Task<ResponseDto<List<PropertyLiteDto>>> GetPropertiesByUserIdAsync(string userId, string language);

        // Pending (under review)
        Task<ResponseDto<List<PropertyLiteDto>>> GetUnderReviewPropertiesByUserIdAsync(string userId, string language);

        // Rejected
        Task<ResponseDto<List<PropertyLiteDto>>> GetRejectedPropertiesByUserIdAsync(string userId, string language);

        // Draft
        Task<ResponseDto<List<PropertyLiteDto>>> GetDraftPropertiesByUserIdAsync(string userId, string language);

        Task<ResponseDto<BusinessOwnerInfoDto>> GetBusinessOwnerInfoAsync(string userId, string lang);
        Task<ResponseDto<List<PropertyLiteDto>>> GetPropertiesAsync(PropertyFilterViewModel filters, string language);
        Task<ResponseDto<PropertyDetailsDto>> GetPropertyDetailsAsync(long id, string language);
        Task<ResponseDto<object>> CreateStepOneAsync(CreatePropertyStepOneViewModel model);
        Task<ResponseDto<object>> CreateStepThreeAsync(AddPropertyStepThreeDto model);
        Task<ResponseDto<object>> CreateStepFourAsync(AddPropertyStepFourDto model);
        Task<ResponseDto<object>> CreateStepFiveAsync(AddPropertyStepFiveDto model);
        Task<ResponseDto<object>> CreateStepSixAsync(AddPropertyStepSixDto model);
        Task<ResponseDto<object>> FinalizePropertyAsync(long propertyId);
        Task<ResponseDto<FullPropertyDetailsDto>> GetFullDetailsForEditAsync(long propertyId, string lang);
        Task<ResponseDto<object>> EditPropertyAsync(FullPropertyDetailsDto model, string lang);

    }
}