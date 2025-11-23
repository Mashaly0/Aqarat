using Aqarat.Web.Controllers;
using Aqarat.Web.Services.Implementations;
using Aqarat.Web.Services.Sessions;
using Microsoft.Extensions.Localization;

namespace Aqarat.Web.Services.Interfaces
{
    public interface IAppService
    {
        IApiNafathService _nafathService { get; }
        IApiPolicyService _policyApiService { get; }
        IApiAdvertisementService _advertisementService { get; }
        IApiDashboardService _apiDashboardService { get; }
        IConfiguration _configuration { get; }
        IApiAccountService _AccountService { get; }
        IApiPropertyRequestService _propertyRequestApiService { get; }
        AuthSessionManager _authSessionManager { get; }
        IApiPropertyService _propertyApiService { get; }
        AddPropertySessionManager _addPropertySessionManager { get; }
        IStringLocalizer<BaseController> _localizer { get; }
        RegistrationSessionManager _regSession { get; }
    }
}
