using Aqarat.Web.DTOs;
using Aqarat.Web.Services.Interfaces;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Aqarat.Web.Services.Implementations
{
    public class BaseApiService : IBaseApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _ctx;
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public BaseApiService(IHttpClientFactory httpClientFactory, IConfiguration config, IHttpContextAccessor ctx)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
            _ctx = ctx;
        }

        public HttpClient CreateClient(string? language = null)
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(_config["ApiSettings:BaseUrl"]!);

            // Accept-Language
            var culture = language ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            client.DefaultRequestHeaders.AcceptLanguage.ParseAdd(culture);

            // Authorization ⬇️
            var token = _ctx.HttpContext?.Session.GetString("Token");
            if (!string.IsNullOrWhiteSpace(token))
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

            return client;
        }

        public async Task<ResponseDto<T>> GetAsync<T>(string url, string? language = "ar")
        {
            var client = CreateClient(language);
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return new ResponseDto<T>
                {
                    IsSuccess = false,
                    Message = $"HTTP Error: {response.StatusCode}"
                };
            }

            var result = await response.Content.ReadFromJsonAsync<ResponseDto<T>>(_jsonOptions);
            return result!;
        }

        public async Task<ResponseDto<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest data, string? language = null)
        {
            var client = CreateClient(language);
            var response = await client.PostAsJsonAsync(url, data);

            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    var errorResult = JsonSerializer.Deserialize<ResponseDto<TResponse>>(content, _jsonOptions);
                    return errorResult ?? new ResponseDto<TResponse>
                    {
                        IsSuccess = false,
                        Message = $"HTTP Error: {response.StatusCode}. Raw content: {content}"
                    };
                }
                catch
                {
                    return new ResponseDto<TResponse>
                    {
                        IsSuccess = false,
                        Message = $"HTTP Error: {response.StatusCode}. Raw content: {content}"
                    };
                }
            }

            var result = JsonSerializer.Deserialize<ResponseDto<TResponse>>(content, _jsonOptions);
            return result!;
        }

        public async Task<ResponseDto<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest data, string? language = null)
        {
            var client = CreateClient(language);
            var response = await client.PutAsJsonAsync(url, data);

            if (!response.IsSuccessStatusCode)
                return new ResponseDto<TResponse> { IsSuccess = false, Message = $"HTTP Error: {response.StatusCode}" };

            var result = await response.Content.ReadFromJsonAsync<ResponseDto<TResponse>>(_jsonOptions);
            return result!;
        }

        public async Task<ResponseDto<bool>> DeleteAsync(string url, string? language = null)
        {
            var client = CreateClient(language);
            var response = await client.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
                return new ResponseDto<bool> { IsSuccess = false, Message = $"HTTP Error: {response.StatusCode}" };

            var result = await response.Content.ReadFromJsonAsync<ResponseDto<bool>>(_jsonOptions);
            return result!;
        }

        public async Task<ResponseDto<T>> PostMultipartAsync<T>(string url, MultipartFormDataContent content, string? language = null)
        {
            var client = CreateClient(language);
            var response = await client.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
                return new ResponseDto<T> { IsSuccess = false, Message = $"HTTP Error: {response.StatusCode}" };

            var result = await response.Content.ReadFromJsonAsync<ResponseDto<T>>(_jsonOptions);
            return result!;
        }

        public async Task<ResponseDto<T>> PutMultipartAsync<T>(string url, MultipartFormDataContent content, string? language = null)
        {
            var client = CreateClient(language);
            var response = await client.PutAsync(url, content);

            // إذا الـ API يرجّع ResponseDto<T> فهذا يكفي:
            try
            {
                var result = await response.Content.ReadFromJsonAsync<ResponseDto<T>>(_jsonOptions);
                if (result != null)
                    return result;

                // لو ما قدر يقرأ ResponseDto<T> لأي سبب:
                return new ResponseDto<T>
                {
                    IsSuccess = response.IsSuccessStatusCode,
                    Message = response.IsSuccessStatusCode ? null : $"HTTP Error: {response.StatusCode}"
                };
            }
            catch
            {
                // fallback عام
                var raw = await response.Content.ReadAsStringAsync();
                return new ResponseDto<T>
                {
                    IsSuccess = response.IsSuccessStatusCode,
                    Message = response.IsSuccessStatusCode ? null : $"HTTP Error: {response.StatusCode}. Raw: {raw}"
                };
            }
        }



    }
}