namespace DrShabanpourClinic.Core.Middleware
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        private static readonly HashSet<string> PrivatePrefixes = new(StringComparer.OrdinalIgnoreCase)
        {
            "/account", "/admin", "/sitesettings", "/seosettings",
            "/services", "/guidance", "/workingdays", "/faqs",
            "/navitems", "/seopages", "/media", "/auditlogs", "/users"
        };

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value ?? string.Empty;
            bool isPrivate = PrivatePrefixes.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase));
            bool isUpload = path.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase);

            // Prevent script execution if anyone ever links directly to an uploaded SVG/file
            if (isUpload && path.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.Headers["Content-Security-Policy"] = "default-src 'none'; sandbox;";
            }

            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers.Remove("Server");
                headers.Remove("X-Powered-By");
                headers.Remove("X-Powered-By-Plesk");
                headers.Remove("X-AspNet-Version");

                headers["X-Content-Type-Options"] = "nosniff";
                headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";
                headers["X-Frame-Options"] = isPrivate ? "DENY" : "SAMEORIGIN";

                if (isPrivate)
                {
                    headers["X-Robots-Tag"] = "noindex, nofollow, noarchive, nosnippet";
                    headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
                    headers["Pragma"] = "no-cache";
                    headers["Content-Security-Policy"] =
                        "default-src 'self'; " +
                        "script-src 'self' 'unsafe-inline'; " +
                        "style-src 'self' 'unsafe-inline'; " +
                        "font-src 'self'; " +
                        "img-src 'self' data: blob:; " +
                        "connect-src 'self'; " +
                        "frame-src 'self' https://www.openstreetmap.org https://openstreetmap.org https://www.google.com https://neshan.org; " +
                        "frame-ancestors 'none'; " +
                        "base-uri 'self'; " +
                        "form-action 'self';";
                }
                else if (!isUpload)
                {
                    headers["Content-Security-Policy"] =
                        "default-src 'self'; " +
                        "script-src 'self'; " +
                        "style-src 'self' 'unsafe-inline'; " +
                        "font-src 'self'; " +
                        "img-src 'self' data:; " +
                        "connect-src 'self'; " +
                        "frame-src https://www.openstreetmap.org https://openstreetmap.org https://www.google.com https://neshan.org; " +
                        "frame-ancestors 'self'; " +
                        "base-uri 'self'; " +
                        "form-action 'self';";
                }

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }
}
