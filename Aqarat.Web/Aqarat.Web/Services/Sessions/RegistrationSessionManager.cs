using Aqarat.Web.Models.Sessions;
using System.Text.Json;

namespace Aqarat.Web.Services.Sessions
{
    public class RegistrationSessionManager
    {
        private const string SessionKey = "RegistrationData";
        private readonly IHttpContextAccessor _ctx;

        public RegistrationSessionManager(IHttpContextAccessor ctx)
        {
            _ctx = ctx;
        }

        public RegistrationSessionModel Get()
        {
            var json = _ctx.HttpContext?.Session.GetString(SessionKey);
            return json == null ? new RegistrationSessionModel() : JsonSerializer.Deserialize<RegistrationSessionModel>(json)!;
        }

        public void Set(RegistrationSessionModel model)
        {
            var json = JsonSerializer.Serialize(model);
            _ctx.HttpContext?.Session.SetString(SessionKey, json);
        }

        public void Clear()
        {
            _ctx.HttpContext?.Session.Remove(SessionKey);
        }
    }

}
