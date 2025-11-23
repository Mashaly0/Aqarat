using Aqarat.Web.DTOs;
using Aqarat.Web.DTOs.Dashboard;
using Aqarat.Web.Helpers;
using Aqarat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Json;
using static Aqarat.Web.DTOs.Dashboard.SettingsGeneralDTOs;

namespace Aqarat.Web.Services.Implementations
{
    public class ApiDashboardService : BaseApiService, IApiDashboardService
    {
        public ApiDashboardService(IHttpClientFactory factory, IConfiguration config, IHttpContextAccessor ctx)
            : base(factory, config, ctx) { }


        #region MetaData 
        public async Task<List<LoockUpDto<Guid>>> GetPropertyFeatures(string? language = "ar")
        {
            var client = CreateClient();
            var response = await client.GetFromJsonAsync<ResponseDto<List<LoockUpDto<Guid>>>>("api/properties/property-features");

            if (response is null || !response.IsSuccess)
                return new List<LoockUpDto<Guid>>(); // أو يمكن رمي استثناء

            return response.Data ?? new List<LoockUpDto<Guid>>();
        }
        public async Task<List<CityDto>> GetCities(string? language = "ar")
        {
            var client = CreateClient();
            var response = await client.GetFromJsonAsync<ResponseDto<List<CityDto>>>("api/properties/get-cities");

            if (response is null || !response.IsSuccess)
                return new List<CityDto>(); // أو يمكن رمي استثناء

            return response.Data ?? new List<CityDto> ();
        }
        public async Task<List<DistrictDto>> GetDistrictsByCity(int cityId, string? language = "ar")
        {
            var client = CreateClient();
            var response = await client.GetFromJsonAsync<ResponseDto<List<DistrictDto>>>($"api/properties/districts/by-city?cityId={cityId}");

            if (response is null || !response.IsSuccess)
                return new List<DistrictDto>(); // أو يمكن رمي استثناء

            return response.Data ?? new List<DistrictDto>();
        }
        public async Task<List<PropertyTypeDto>> GetPropertyTypesByCategory(string? CategoryId=null)
        {
            var client = CreateClient();
            var response = await client.GetFromJsonAsync<ResponseDto<List<PropertyTypeDto>>>($"api/properties/property-types/by-category/{CategoryId}");

            if (response is null || !response.IsSuccess)
                return new List<PropertyTypeDto>(); // أو يمكن رمي استثناء

            return response.Data ?? new List<PropertyTypeDto>();
        }
        public async Task<List<DistrictDto>> GetProperityFeaturs(string? language = "ar")
        {
            var client = CreateClient();
            var response = await client.GetFromJsonAsync<ResponseDto<List<DistrictDto>>>("api/properties/get-cities");

            if (response is null || !response.IsSuccess)
                return new List<DistrictDto>(); // أو يمكن رمي استثناء

            return response.Data ?? new List<DistrictDto>();
        }
        public async Task<List<CategoryWithTypesDto>> GetProperityCategories()
        {
            var client = CreateClient();
            var response = await client.GetFromJsonAsync<ResponseDto<List<CategoryWithTypesDto>>>("api/web-dashboard/property-Categories");

            if (response is null || !response.IsSuccess)
                return new List<CategoryWithTypesDto>(); // أو يمكن رمي استثناء

            return response.Data ?? new List<CategoryWithTypesDto>();
        }

        #endregion
        #region 🏢 Offices
        #endregion

        #region 👤 Owners
        #endregion

        #region 👥 Users

        public async Task<ResponseDto<AdminUserDetailsDto>> GetUserDetailsForAdminAsync(string userId, string? language = "ar")
        {
            return await GetAsync<AdminUserDetailsDto>($"{ApiEndpoints.GetUserDetailsForAdmin}/{userId}", language);
        }

        public async Task<ResponseDto<bool>> UpdateUserForAdminAsync(AdminUpdateUserRequestDto dto, string language = "ar")
        {
            return await PutAsync<AdminUpdateUserRequestDto, bool>(ApiEndpoints.UpdateUserForAdmin, dto, language);
        }



        #endregion

        #region 🏠 Properties
        public async Task<List<CategoryWithTypesDto>> GetPropertyTypesWithMappingsAsync()
        {
            var client = CreateClient();
            var response = await client.GetFromJsonAsync<ResponseDto<List<CategoryWithTypesDto>>>("api/web-dashboard/property-types-with-mappings");

            if (response is null || !response.IsSuccess)
                return new List<CategoryWithTypesDto>(); // أو يمكن رمي استثناء

            return response.Data ?? new List<CategoryWithTypesDto>();
        }

        public async Task<List<DashboardPropertyAttributeDto>> GetAllPropertyAttributesAsync()
        {
            var client = CreateClient();
            var response = await client.GetFromJsonAsync<ResponseDto<List<DashboardPropertyAttributeDto>>>("api/web-dashboard/attributes");

            if (response is null || !response.IsSuccess)
                return new List<DashboardPropertyAttributeDto>();

            return response.Data ?? new List<DashboardPropertyAttributeDto>();
        }

        public async Task<List<DashboardPropertyFeatureDto>> GetAllPropertyFeaturesAsync()
        {
            var client = CreateClient();
            var response = await client.GetFromJsonAsync<ResponseDto<List<DashboardPropertyFeatureDto>>>("api/web-dashboard/features");

            if (response is null || !response.IsSuccess)
                return new List<DashboardPropertyFeatureDto>();

            return response.Data ?? new List<DashboardPropertyFeatureDto>();
        }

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