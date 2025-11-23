using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Microsoft.Extensions.Configuration;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Aqarat.Infrastructure.Implementations
{
    public class SmsService : ISmsService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public SmsService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<ResponseDto<object>> SendSmsAsync(string phoneNumber, string message, string language)
        {
            try
            {
                var bearerToken = _configuration["Taqnyat:BearerToken"];
                var senderName = _configuration["Taqnyat:SenderName"];

                if (string.IsNullOrEmpty(bearerToken) || string.IsNullOrEmpty(senderName))
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = LocalizationHelper.GetLocalizedMessage("SmsConfigurationMissing", language)
                    };
                }

                var requestUrl = "https://api.taqnyat.sa/v1/messages";

                var requestBody = new
                {
                    recipients = new[] { phoneNumber },
                    body = message,
                    sender = senderName
                };

                var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {bearerToken}");

                var response = await _httpClient.PostAsync(requestUrl, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = true,
                        Message = LocalizationHelper.GetLocalizedMessage("SmsSentSuccessfully", language)
                    };
                }
                else
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = $"{LocalizationHelper.GetLocalizedMessage("SmsFailed", language)}: {responseBody}"
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = $"{LocalizationHelper.GetLocalizedMessage("SmsError", language)}: {ex.Message}"
                };
            }
        }
    }
}