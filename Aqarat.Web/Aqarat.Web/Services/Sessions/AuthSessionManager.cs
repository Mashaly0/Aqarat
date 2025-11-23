using Aqarat.Web.Models.Sessions;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Aqarat.Web.Services.Sessions
{
    public class AuthSessionManager
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SessionKey = "AuthSessionData";

        public AuthSessionManager(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void Set(AuthSessionModel model)
        {
            var json = JsonSerializer.Serialize(model);
            _httpContextAccessor.HttpContext?.Session.SetString(SessionKey, json);
        }

        public AuthSessionModel? Get()
        {
            var json = _httpContextAccessor.HttpContext?.Session.GetString(SessionKey);
            return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<AuthSessionModel>(json);
        }

        public void Clear()
        {
            _httpContextAccessor.HttpContext?.Session.Remove(SessionKey);
        }

        public bool IsAuthenticated()
        {
            var data = Get();
            return data != null && !string.IsNullOrEmpty(data.Token);
        }
    }
}