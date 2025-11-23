using Aqarat.Web.DTOs;
using Aqarat.Web.Helpers;
using Aqarat.Web.Services.Interfaces;
using System.Net.Http;

namespace Aqarat.Web.Services.Implementations
{
    public class ApiAdvertisementService : IApiAdvertisementService
    {
        private readonly IBaseApiService _baseApiService;

        public ApiAdvertisementService(IBaseApiService baseApiService)
        {
            _baseApiService = baseApiService;
        }



        public async Task<ResponseDto<List<AdvertisementDto>>> GetAllAdvertisementsAsync()
        {
            return await _baseApiService.GetAsync<List<AdvertisementDto>>(
                "/api/advertisements/get-all-advertisements", "ar");
        }


        public async Task<ResponseDto<bool>> UpdateAdvertisementAsync(AdvertisementDto model, IFormFile? imageFile)
        {
            using var content = new MultipartFormDataContent();

            content.Add(new StringContent(model.Id.ToString()), nameof(model.Id));
            content.Add(new StringContent(model.Position.ToString()), nameof(model.Position));
            content.Add(new StringContent(model.ClickUrl ?? string.Empty), nameof(model.ClickUrl));
            content.Add(new StringContent(model.DurationInDays.ToString()), nameof(model.DurationInDays));
            content.Add(new StringContent(model.StartDate.ToString("o")), nameof(model.StartDate));
            content.Add(new StringContent(model.IsActive.ToString()), nameof(model.IsActive));
            content.Add(new StringContent(model.IsVerified.ToString()), nameof(model.IsVerified));
            content.Add(new StringContent(model.IsDeleted.ToString()), nameof(model.IsDeleted));

            if (imageFile is not null && imageFile.Length > 0)
            {
                var streamContent = new StreamContent(imageFile.OpenReadStream());
                streamContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(imageFile.ContentType ?? "application/octet-stream");
                content.Add(streamContent, "ImageFile", imageFile.FileName);
            }

            // ✅ PUT multipart
            var result = await _baseApiService.PutMultipartAsync<bool>(
                $"/api/advertisements/update-ad/{model.Id}",
                content,
                "ar"
            );

            // بعض الـ APIs ترجع IsSuccess فقط بدون Data — هذا يتعامل معها بسلاسة
            if (!result.IsSuccess)
                return result;

            if (EqualityComparer<bool>.Default.Equals(result.Data, default))
            {
                // لو السيرفر ما رجّع Data، خلّيناها true طالما IsSuccess = true
                result.Data = true;
            }

            return result;
        }



        public async Task<ResponseDto<AdvertisementDto>> GetAdvertisementByIdAsync(long id, string language = "ar")
        {
            return await _baseApiService.GetAsync<AdvertisementDto>(
                $"/api/advertisements/{id}", language);
        }




        public async Task<ResponseDto<List<AdvertisementStatusDto>>> GetUserApprovedAdsAsync(string userId, string language = "en")
        {
            var url = $"{ApiEndpoints.GetUserApprovedAds}?userId={Uri.EscapeDataString(userId)}";
            return await _baseApiService.GetAsync<List<AdvertisementStatusDto>>(url, language);
        }

        public async Task<ResponseDto<List<AdvertisementStatusDto>>> GetUserUnderReviewAdsAsync(string userId, string language = "en")
        {
            var url = $"{ApiEndpoints.GetUserUnderReviewAds}?userId={Uri.EscapeDataString(userId)}";
            return await _baseApiService.GetAsync<List<AdvertisementStatusDto>>(url, language);
        }

        public async Task<ResponseDto<List<AdvertisementStatusDto>>> GetUserRejectedAdsAsync(string userId, string language = "en")
        {
            var url = $"{ApiEndpoints.GetUserRejectedAds}?userId={Uri.EscapeDataString(userId)}";
            return await _baseApiService.GetAsync<List<AdvertisementStatusDto>>(url, language);
        }



        public async Task<ResponseDto<object>> CreateAdvertisementAsync(CreateAdvertisementDto model)
        {
            var multipartContent = new MultipartFormDataContent();

            multipartContent.Add(new StringContent(model.UserId), "UserId");
            multipartContent.Add(new StringContent(model.Position.ToString()), "Position");
            multipartContent.Add(new StringContent(model.ClickUrl ?? ""), "ClickUrl");
            multipartContent.Add(new StringContent(model.DurationInDays.ToString()), "DurationInDays");
            multipartContent.Add(new StringContent(model.StartDate.ToString("yyyy-MM-ddTHH:mm:ss")), "StartDate");

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var streamContent = new StreamContent(model.ImageFile.OpenReadStream());
                multipartContent.Add(streamContent, "imageFile", model.ImageFile.FileName);
            }

            return await _baseApiService.PostMultipartAsync<object>(
                ApiEndpoints.CreateAdvertisement,
                multipartContent
            );
        }


    }
}