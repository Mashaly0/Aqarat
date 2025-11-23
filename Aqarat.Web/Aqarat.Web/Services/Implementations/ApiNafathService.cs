using Aqarat.Web.DTOs;
using Aqarat.Web.Helpers;
using Aqarat.Web.Services.Interfaces;
using System.Threading.Tasks;

namespace Aqarat.Web.Services.Implementations
{
    public class ApiNafathService : IApiNafathService
    {
        private readonly IBaseApiService _baseApi;

        public ApiNafathService(IBaseApiService baseApi)
        {
            _baseApi = baseApi;
        }

        public async Task<ResponseDto<object>> CreateRequestAsync(string nationalId)
        {
            var body = new { nationalId, service = "DigitalServiceEnrollmentWithoutBio" };
            return await _baseApi.PostAsync<object, object>(ApiEndpoints.NafathCreateRequest, body, "ar");
        }

        public async Task<ResponseDto<object>> CheckStatusAsync(string nationalId, string transId, string random)
        {
            var body = new { nationalId, transId, random };
            return await _baseApi.PostAsync<object, object>(ApiEndpoints.NafathCheckStatus, body, "ar");
        }
    }
}