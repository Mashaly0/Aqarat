using Aqarat.Web.DTOs;

namespace Aqarat.Web.Services.Interfaces
{
    public interface IApiPolicyService
    {
        Task<ResponseDto<string>> GetPolicyAsync(string key, string lang);

    }
}
