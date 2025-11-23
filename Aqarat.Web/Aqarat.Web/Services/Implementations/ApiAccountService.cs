using Aqarat.Web.DTOs;
using Aqarat.Web.Helpers;
using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.ViewModels;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;


namespace Aqarat.Web.Services.Implementations
{
    public class ApiAccountService : IApiAccountService
    {
        private readonly IBaseApiService _baseApi;

        public ApiAccountService(IBaseApiService baseApi)
        {
            _baseApi = baseApi;
        }
        public async Task<ResponseDto<object>> RegisterStep3Async(RegisterStep3ViewModel model)
        {
            return await _baseApi.PostAsync<RegisterStep3ViewModel, object>(
                ApiEndpoints.RegisterStep3,
                model
            );
        }

        public async Task<ResponseDto<List<FalLicenseDto>>> GetFalLicensesAsync(string? language = null)
        {
            return await _baseApi.GetAsync<List<FalLicenseDto>>("/api/auth/get-fal-licenses", language);
        }


        public async Task<ResponseDto<object>> RegisterStep2Async(RegisterStep2ViewModel model)
        {
            var content = new MultipartFormDataContent();

            content.Add(new StringContent(model.PhoneNumber), "PhoneNumber");
            content.Add(new StringContent(model.UserTypeName ?? ""), "UserTypeName");
            content.Add(new StringContent(model.Email ?? ""), "Email");
            content.Add(new StringContent(model.ContactPhoneNumber ?? ""), "ContactPhoneNumber");
            content.Add(new StringContent(model.WhatsAppNumber ?? ""), "WhatsAppNumber");
            content.Add(new StringContent(model.BusinessName ?? ""), "BusinessName");
            content.Add(new StringContent(model.CommercialRegistrationNumber ?? ""), "CommercialRegistrationNumber");

            if (model.CityId.HasValue)
                content.Add(new StringContent(model.CityId.ToString()!), "CityId");

            if (model.DistrictId.HasValue)
                content.Add(new StringContent(model.DistrictId.ToString()!), "DistrictId");

            if (model.Latitude.HasValue)
                content.Add(new StringContent(model.Latitude.Value.ToString("0.######", CultureInfo.InvariantCulture)), "Latitude");

            if (model.Longitude.HasValue)
                content.Add(new StringContent(model.Longitude.Value.ToString("0.######", CultureInfo.InvariantCulture)), "Longitude");

            //if (model.CommercialRegistrationDocument != null)
            //{
            //    var fileContent = new StreamContent(model.CommercialRegistrationDocument.OpenReadStream());
            //    fileContent.Headers.ContentType = new MediaTypeHeaderValue(model.CommercialRegistrationDocument.ContentType);
            //    content.Add(fileContent, "commercialRegistrationDocument", model.CommercialRegistrationDocument.FileName);
            //}

            if (model.BusinessLogo != null)
            {
                var fileContent = new StreamContent(model.BusinessLogo.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(model.BusinessLogo.ContentType);
                content.Add(fileContent, "businessLogo", model.BusinessLogo.FileName);
            }

            return await _baseApi.PostMultipartAsync<object>("/api/auth/register-step2", content);
        }



        public async Task<ResponseDto<JsonElement>> CheckPhoneStatusAsync(string phoneNumber, string? language = "ar")
        {
            return await _baseApi.GetAsync<JsonElement>($"/api/auth/check-phone?phoneNumber={phoneNumber}", language);
        }



        public async Task<ResponseDto<object>> RegisterAsync(RegisterDto dto, string? language = "ar")
        {
            return await _baseApi.PostAsync<RegisterDto, object>("/api/auth/register-step1", dto, language);
        }


        public async Task<List<MemberDto>> GetRegisteredMembersAsync(string? language = "ar")
        {
            var client = _baseApi.CreateClient(language);
            var resp = await client.GetAsync("api/DistrictRating/registered-members");
            resp.EnsureSuccessStatusCode();

            var wrapper = await resp.Content.ReadFromJsonAsync<ResponseDto<List<MemberDto>>>();
            return wrapper?.Data ?? new List<MemberDto>();
        }

        public async Task<List<MemberDto>> GetVotedMembersAsync(string? language = "ar")
        {
            var client = _baseApi.CreateClient(language);
            var resp = await client.GetAsync("api/DistrictRating/voted-members");
            resp.EnsureSuccessStatusCode();

            var wrapper = await resp.Content.ReadFromJsonAsync<ResponseDto<List<MemberDto>>>();
            return wrapper?.Data ?? new List<MemberDto>();
        }

        public async Task<ResponseDto<object>> VerifyOtpAsync(VerifyOtpDto dto, string? language = "ar")
        {
            return await _baseApi.PostAsync<VerifyOtpDto, object>("/api/auth/verify-otp", dto, language);
        }


        public async Task<ResponseDto<object>> LoginAsync(LoginRequestDto dto, string? language = "ar")
        {
            return await _baseApi.PostAsync<LoginRequestDto, object>("/api/auth/login", dto, language);
        }


    }
}