using Aqarat.Web.DTOs;
using Aqarat.Web.DTOs.Dashboard;
using static Aqarat.Web.DTOs.Dashboard.SettingsGeneralDTOs;

namespace Aqarat.Web.Services.Interfaces
{
    public interface IApiDashboardService
    {

        #region MetaData
        Task<List<CityDto>> GetCities(string language);
        Task<List<DistrictDto>> GetDistrictsByCity(int cityId, string? language = "ar");
        Task<List<DistrictDto>> GetProperityFeaturs(string language);
        Task<List<LoockUpDto<Guid>>> GetPropertyFeatures(string? language = "ar");
        Task<List<CategoryWithTypesDto>> GetProperityCategories();
        Task<List<PropertyTypeDto>> GetPropertyTypesByCategory(string? CategoryId);
        #endregion

        #region 🏢 Offices
        #endregion

        #region 👤 Owners
        #endregion

        #region 👥 Users

        Task<ResponseDto<AdminUserDetailsDto>> GetUserDetailsForAdminAsync(string userId, string? language = "ar");
        Task<ResponseDto<bool>> UpdateUserForAdminAsync(AdminUpdateUserRequestDto dto, string? language = null);

        #endregion

        #region 🏠 Properties

        Task<List<CategoryWithTypesDto>> GetPropertyTypesWithMappingsAsync();
        Task<List<DashboardPropertyAttributeDto>> GetAllPropertyAttributesAsync();
        Task<List<DashboardPropertyFeatureDto>> GetAllPropertyFeaturesAsync();

        #endregion

        #region 📝 Property Requests
        #endregion

        #region 📢 Advertisements
        #endregion

        #region 💳 Payments
        #endregion

        #region 🔐 Roles & Admins
        #endregion

        #region ⚙️ Settings
        #endregion








    }
}