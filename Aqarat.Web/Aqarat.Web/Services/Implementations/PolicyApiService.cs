using Aqarat.Web.DTOs;
using Aqarat.Web.Helpers;
using Aqarat.Web.Services.Interfaces;

namespace Aqarat.Web.Services.Implementations
{
    public class PolicyApiService : IApiPolicyService
    {
        private readonly IBaseApiService _baseApiService;

        public PolicyApiService(IBaseApiService baseApiService)
        {
            _baseApiService = baseApiService;
        }

        public async Task<ResponseDto<string>> GetPolicyAsync(string key, string lang)
        {
            var endpoint = string.Format(ApiEndpoints.GetPolicy, key);
            return await _baseApiService.GetAsync<string>(endpoint, lang);
        }
    }

}
