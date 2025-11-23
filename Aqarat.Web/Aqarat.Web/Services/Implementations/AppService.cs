using Aqarat.Web.Controllers;
using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.Services.Sessions;
using Microsoft.Extensions.Localization;

namespace Aqarat.Web.Services.Implementations
{
    public class AppService : IAppService
    {
        public IConfiguration _configuration { get; private set; }
        public IStringLocalizer<BaseController> _localizer { get; private set; }
        public IApiNafathService _nafathService { get; private set; }
        public IApiPolicyService _policyApiService{ get; private set; }
        public IApiAdvertisementService _advertisementService{ get; private set; }
        public IApiDashboardService _apiDashboardService{ get; private set; }
        public IApiAccountService _AccountService { get; private set; }
        public IApiPropertyRequestService _propertyRequestApiService{ get; private set; }
        public AuthSessionManager _authSessionManager{ get; private set; }
        public IApiPropertyService _propertyApiService{ get; private set; }
        public AddPropertySessionManager _addPropertySessionManager{ get; private set; }
        public RegistrationSessionManager _regSession{ get; private set; }
        public AppService(IConfiguration configuration, IStringLocalizer<BaseController> factory, IApiNafathService apiNafath
            , IApiPolicyService policyService , IApiAdvertisementService advertisementService, IApiDashboardService dashboardService
            , IApiAccountService apiAccount, IApiPropertyRequestService requestService, AuthSessionManager authSession
            , IApiPropertyService apiProperty, AddPropertySessionManager addProperty )
        {
            _configuration = configuration;
            _localizer = factory;
            _nafathService = apiNafath;
            _policyApiService = policyService;
            _advertisementService = advertisementService;
            _apiDashboardService = dashboardService;
            _AccountService = apiAccount;
            _propertyApiService = apiProperty;
            _propertyRequestApiService = requestService;
            _addPropertySessionManager = addProperty;
            _authSessionManager = authSession;
        }

    }
}
