using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace Aqarat.Application.Utilities
{
    public static class GetClientIp
    {
        public static string FromHttpContext(HttpContext context)
        {
            if (context == null)
                //return "0.0.0.0";
                return "10.1.1.5";

            // أولاً: جرّب قراءة X-Forwarded-For (إذا وراك Proxy)
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                var ip = forwardedFor.Split(',').FirstOrDefault()?.Trim();
                //return ip ?? "0.0.0.0";
                return ip ?? "10.1.1.5";
            }

            var ipAddr = context.Connection.RemoteIpAddress;
            if (ipAddr == null)
                //  return "0.0.0.0";
                return "10.1.1.5";

            // ✅ إذا كان loopback (::1 أو 127.0.0.1)
            if (IPAddress.IsLoopback(ipAddr))
                return "127.0.0.1";

            // ✅ إذا IPv6 نحوله إلى IPv4
            if (ipAddr.AddressFamily == AddressFamily.InterNetworkV6)
                ipAddr = ipAddr.MapToIPv4();

            return ipAddr.ToString();
        }
    }
}