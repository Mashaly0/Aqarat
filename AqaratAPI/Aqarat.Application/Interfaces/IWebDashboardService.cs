using Aqarat.Application.DTOs;
using Aqarat.Application.DTOs.WebDashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Aqarat.Application.DTOs.WebDashboard.SettingsGeneralDTOs;


namespace Aqarat.Application.Interfaces
{
    public interface IWebDashboardService
    {

        #region 🏢 Offices
        #endregion

        #region 👤 Owners
        #endregion

        #region 👥 Users

        Task<ResponseDto<bool>> UpdateUserForAdminAsync(AdminUpdateUserRequestDto dto, string language);

        Task<ResponseDto<AdminUserDetailsDto>> GetUserDetailsForAdminAsync(string userId, string language);

        Task<ResponseDto<List<AdminUserDetailsDto>>> GetAllUsersDetailsForAdminAsync(string language, string? requiredType);

        #endregion

        #region 🏠 Properties

        Task<ResponseDto<object>> UpdatePropertyStatusOnlyAsync(long id, byte status);

        Task<ResponseDto<object>> UpdatePropertyStatusAsync(long id, string field, object value);

        #endregion

        #region 📝 Property Requests


        Task<List<PropertyRequestSimpleDto>> GetAllPropertyRequestsSimpleAsync(string language, string? requiredType);


        #endregion

        #region 📢 Advertisements
        #endregion

        #region 💳 Payments
        #endregion

        #region 🔐 Roles & Admins
        #endregion

        #region ⚙️ Settings
        Task<ResponseDto<List<CategoryWithTypesDto>>> GetCategories();
        Task<ResponseDto<List<CategoryWithTypesDto>>> GetCategoriesWithTypesAndMappingsAsync();
        Task<ResponseDto<List<DashboardPropertyAttributeDto>>> GetAllPropertyAttributesAsync(string language);
        Task<ResponseDto<List<DashboardPropertyFeatureDto>>> GetAllPropertyFeaturesAsync(string language);
        Task<ResponseDto<bool>> MapAttributeToTypeAsync(MapAttributeToTypeDto dto);
        Task<ResponseDto<bool>> MapFeatureToTypeAsync(MapFeatureToTypeDto dto);
        Task<ResponseDto<bool>> UnmapAttributeAsync(int id);
        Task<ResponseDto<bool>> UnmapFeatureAsync(int id);
        Task<ResponseDto<bool>> AddPropertyTypeAsync(AddPropertyTypeDto dto);
        Task<ResponseDto<bool>> DeletePropertyTypeAsync(int id);


        #endregion





    }

}
