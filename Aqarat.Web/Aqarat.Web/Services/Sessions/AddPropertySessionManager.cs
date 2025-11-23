using Aqarat.Web.Models.Sessions;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Aqarat.Web.Services.Sessions
{
    public class AddPropertySessionManager
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SessionKey = "AddPropertySessionData";

        public AddPropertySessionManager(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void Set(AddPropertySessionModel model)
        {
            var json = JsonSerializer.Serialize(model);
            _httpContextAccessor.HttpContext?.Session.SetString(SessionKey, json);
        }

        public AddPropertySessionModel? Get()
        {
            var json = _httpContextAccessor.HttpContext?.Session.GetString(SessionKey);
            return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<AddPropertySessionModel>(json);
        }

        public void Clear()
        {
            _httpContextAccessor.HttpContext?.Session.Remove(SessionKey);
        }

        public bool HasProperty()
        {
            var model = Get();
            return model != null && model.PropertyId != null;
        }
    }
}