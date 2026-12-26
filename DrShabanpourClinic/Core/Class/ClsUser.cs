using System.Security.Claims;

namespace DrShabanpourClinic.Core.Class
{
    public class ClsUser
    {
        public string GetUserId(IHttpContextAccessor? httpContextAccessor)
        {
            return httpContextAccessor?.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        public string GetUserName(IHttpContextAccessor? httpContextAccessor)
        {
            return httpContextAccessor?.HttpContext?.User?.Identity?.Name ?? "anonymous";
        }

        public string GetClientIp(IHttpContextAccessor? httpContextAccessor)
        {
            var context = httpContextAccessor?.HttpContext;
            if (context == null) return string.Empty;

            // Only trust RemoteIpAddress unless ForwardedHeadersMiddleware is explicitly configured with known proxies.
            var ip = context.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
            return ClsSecurity.Truncate(ip, 64);
        }

        public string GetUserAgent(IHttpContextAccessor? httpContextAccessor)
        {
            var ua = httpContextAccessor?.HttpContext?.Request.Headers.UserAgent.ToString() ?? string.Empty;
            return ClsSecurity.Truncate(ua, 300);
        }
    }
}
