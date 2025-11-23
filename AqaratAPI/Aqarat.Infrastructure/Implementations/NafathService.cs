using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Aqarat.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Aqarat.Infrastructure.Implementations
{
    public class NafathAuthService : INafathAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;


        public NafathAuthService(HttpClient httpClient, IConfiguration config, IHttpContextAccessor httpContextAccessor, UserManager<ApplicationUser> userManager)
        {
            _httpClient = httpClient;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }

        private string BuildXForwardedFor(HttpContext context)
        {
            var clientIp = GetClientIp.FromHttpContext(context); // يجيب IP المستخدم
            var serverIp = _config["Nafath:ServerIp"]; // من appsettings.json
            return $"{clientIp},{serverIp}";
        }


        public async Task<ResponseDto<object>> CreateRequestAsync(NafathRequestDto dto, string language = "en")
        {
            try
            {


                // تحديث nationalId بناءً على phonenumebr (إن وُجدا)
                if (!string.IsNullOrWhiteSpace(dto?.phonenumebr) && !string.IsNullOrWhiteSpace(dto?.nationalId))
                {
                    // نبحث بالمطابقة على PhoneNumber أو UserName لأننا نستخدم الهاتف كـ UserName
                    var user = await _userManager.Users
                        .FirstOrDefaultAsync(u => u.PhoneNumber == dto.phonenumebr || u.UserName == dto.phonenumebr);

                    if (user != null)
                    {
                        // لو مختلف أو غير مُخزن — حدّثه
                        if (!string.Equals(user.nationalId, dto.nationalId, StringComparison.Ordinal))
                        {
                            user.nationalId = dto.nationalId;
                            user.UpdatedAt = DateTime.UtcNow;

                            var updateRes = await _userManager.UpdateAsync(user);
                            // لو حبيت، سجل أي خطأ بدون إيقاف تدفق نفاذ:
                            // if (!updateRes.Succeeded) { /* log */ }
                        }
                    }
                    // else: ما لقينا المستخدم — نكمل بدون تعطيل طلب نفاذ
                }


                var baseUrl = _config["Nafath:BaseUrl"]!.TrimEnd('/');
                var appId = _config["Nafath:AppId"];
                var appKey = _config["Nafath:AppKey"];

                var requestId = Guid.NewGuid().ToString(); // UUID required

                var request = new HttpRequestMessage(HttpMethod.Post,
                    $"{baseUrl}/api/v1/mfa/request?local=ar&requestId={requestId}");

                request.Headers.Add("APP-ID", appId);
                request.Headers.Add("APP-KEY", appKey);
                //request.Headers.Add("X-Forwarded-For", BuildXForwardedFor(_httpContextAccessor.HttpContext));
                request.Headers.Add("X-Forwarded-For", "185.230.210.97,185.230.210.97");


                request.Content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);
                var body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        StatusCode = (int)response.StatusCode,
                        Message = $"Nafath Create Request failed: {body}"
                    };
                }

                return new ResponseDto<object>
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Message = "Nafath request created successfully.",
                    Data = JsonSerializer.Deserialize<object>(body)
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = $"Exception: {ex.Message}"
                };
            }
        }


        public async Task<ResponseDto<object>> CheckStatusAsync(NafathRequestStatusDto dto, string language = "en")
        {
            try
            {
                var baseUrl = _config["Nafath:BaseUrl"];
                var appId = _config["Nafath:AppId"];
                var appKey = _config["Nafath:AppKey"];

                var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/v1/mfa/request/status");

                request.Headers.Add("APP-ID", appId);
                request.Headers.Add("APP-KEY", appKey);
                request.Headers.Add("X-Forwarded-For", BuildXForwardedFor(_httpContextAccessor.HttpContext));

                request.Content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);
                var body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        StatusCode = (int)response.StatusCode,
                        Message = $"Nafath Check Status failed: {body}"
                    };
                }

                return new ResponseDto<object>
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Message = "Nafath status retrieved successfully.",
                    Data = JsonSerializer.Deserialize<object>(body)
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = $"Exception: {ex.Message}"
                };
            }
        }


    }
}
