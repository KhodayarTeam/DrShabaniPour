using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;

namespace DrShabanpourClinic.Core.Class
{
    public record ImageValidationResult(
        bool IsValid,
        string? ErrorMessage,
        string DetectedContentType,
        int? Width,
        int? Height);

    public static class ClsSecurity
    {
        private static readonly HashSet<string> ReservedSlugs = new(StringComparer.OrdinalIgnoreCase)
        {
            "admin", "admindashboard", "account", "home", "error", "statuscode",
            "sitesettings", "seosettings", "services", "guidance", "workingdays",
            "faqs", "navitems", "seopages", "media", "auditlogs", "users",
            "robots.txt", "sitemap.xml", "favicon.ico", "favicon.svg", "apple-touch-icon.png",
            "uploads", "images", "aorc", "css", "js", "lib", "api", "health", "login", "logout"
        };

        private static readonly HashSet<string> AllowedMapHosts = new(StringComparer.OrdinalIgnoreCase)
        {
            "www.openstreetmap.org",
            "openstreetmap.org",
            "www.google.com",
            "maps.google.com",
            "neshan.org",
            "www.neshan.org"
        };

        private static readonly HashSet<string> AllowedSvgElements = new(StringComparer.OrdinalIgnoreCase)
        {
            "svg", "g", "path", "circle", "ellipse", "rect", "line", "polyline", "polygon",
            "defs", "linearGradient", "radialGradient", "stop", "clipPath", "title"
        };

        private static readonly HashSet<string> ForbiddenSvgAttributes = new(StringComparer.OrdinalIgnoreCase)
        {
            "href", "xlink:href", "style"
        };

        public static string Truncate(string? value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLength ? value : value[..maxLength];
        }

        public static bool IsSafeUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            var trimmed = url.Trim();

            if (trimmed.StartsWith('#')) return true;
            if (trimmed.StartsWith('/') && !trimmed.StartsWith("//")) return true;

            if (Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
            {
                return uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase)
                    || uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase)
                    || uri.Scheme.Equals("tel", StringComparison.OrdinalIgnoreCase)
                    || uri.Scheme.Equals("mailto", StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }

        public static bool IsSafeAbsoluteHttpUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            return Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
                && (uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase)
                    || uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase));
        }

        public static bool IsAllowedMapEmbedUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)) return false;
            if (!uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase)) return false;
            if (!AllowedMapHosts.Contains(uri.Host)) return false;

            var path = uri.AbsolutePath.ToLowerInvariant();
            return path.Contains("/export/embed.html")
                || path.Contains("/maps/embed")
                || path.Contains("/maps/iframe");
        }

        public static string? NormalizeSlug(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            var slug = input.Trim().ToLowerInvariant();
            slug = Regex.Replace(slug, @"[^a-z0-9\-]+", "-");
            slug = Regex.Replace(slug, @"-{2,}", "-").Trim('-');

            if (slug.Length < 2 || slug.Length > 100) return null;
            if (ReservedSlugs.Contains(slug)) return null;
            return slug;
        }

        public static bool IsValidSlug(string? slug)
        {
            if (string.IsNullOrWhiteSpace(slug)) return false;
            if (ReservedSlugs.Contains(slug)) return false;
            return Regex.IsMatch(slug, @"^[a-z0-9][a-z0-9\-]{0,98}[a-z0-9]$");
        }

        public static string GenerateStrongPassword(int length = 16)
        {
            if (length < 12) length = 12;

            const string uppers = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string lowers = "abcdefghijkmnopqrstuvwxyz";
            const string digits = "23456789";
            const string specials = "!@#$%^&*-_+=";
            string all = uppers + lowers + digits + specials;

            var chars = new char[length];
            chars[0] = uppers[RandomNumberGenerator.GetInt32(uppers.Length)];
            chars[1] = lowers[RandomNumberGenerator.GetInt32(lowers.Length)];
            chars[2] = digits[RandomNumberGenerator.GetInt32(digits.Length)];
            chars[3] = specials[RandomNumberGenerator.GetInt32(specials.Length)];

            for (int i = 4; i < length; i++)
                chars[i] = all[RandomNumberGenerator.GetInt32(all.Length)];

            // Fisher-Yates shuffle using CSPRNG
            for (int i = chars.Length - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }

            return new string(chars);
        }

        public static string ToSafeJsonLd(object payload)
        {
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            var json = JsonSerializer.Serialize(payload, options);
            return json
                .Replace("<", "\\u003c")
                .Replace(">", "\\u003e")
                .Replace("\u2028", "\\u2028")
                .Replace("\u2029", "\\u2029");
        }

        public static ImageValidationResult ValidateAndInspectImage(byte[] bytes, string extension)
        {
            if (bytes == null || bytes.Length == 0)
                return new(false, "فایل انتخاب‌شده خالی است.", "", null, null);

            var ext = extension.ToLowerInvariant();
            switch (ext)
            {
                case ".jpg":
                case ".jpeg":
                    if (bytes.Length < 4 || bytes[0] != 0xFF || bytes[1] != 0xD8 || bytes[2] != 0xFF)
                        return new(false, "محتوای فایل با فرمت JPEG مطابقت ندارد.", "", null, null);
                    var (jw, jh) = TryReadJpegDimensions(bytes);
                    return new(true, null, "image/jpeg", jw, jh);

                case ".png":
                    byte[] pngSig = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
                    if (bytes.Length < 24 || !bytes.AsSpan(0, 8).SequenceEqual(pngSig))
                        return new(false, "محتوای فایل با فرمت PNG مطابقت ندارد.", "", null, null);
                    int pw = ReadBigEndianInt32(bytes, 16);
                    int ph = ReadBigEndianInt32(bytes, 20);
                    if (pw <= 0 || ph <= 0 || pw > 6000 || ph > 6000)
                        return new(false, "ابعاد تصویر PNG نامعتبر است.", "", null, null);
                    return new(true, null, "image/png", pw, ph);

                case ".webp":
                    if (bytes.Length < 12 ||
                        Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF" ||
                        Encoding.ASCII.GetString(bytes, 8, 4) != "WEBP")
                        return new(false, "محتوای فایل با فرمت WebP مطابقت ندارد.", "", null, null);
                    return new(true, null, "image/webp", null, null);

                case ".ico":
                    if (bytes.Length < 6 || bytes[0] != 0x00 || bytes[1] != 0x00 || bytes[2] != 0x01 || bytes[3] != 0x00)
                        return new(false, "محتوای فایل با فرمت ICO مطابقت ندارد.", "", null, null);
                    return new(true, null, "image/x-icon", null, null);

                case ".svg":
                    return ValidateSvg(bytes);

                default:
                    return new(false, "فرمت فایل مجاز نیست. فرمت‌های مجاز: jpg، jpeg، png، webp، ico، svg.", "", null, null);
            }
        }

        private static ImageValidationResult ValidateSvg(byte[] bytes)
        {
            var text = Encoding.UTF8.GetString(bytes);
            if (text.Length > 200_000)
                return new(false, "حجم فایل SVG بیش از حد مجاز است.", "", null, null);

            if (Regex.IsMatch(text, @"<!DOCTYPE|<!ENTITY|<script|<foreignObject|javascript:|data\s*:", RegexOptions.IgnoreCase))
                return new(false, "فایل SVG حاوی تگ‌ها یا دستورات غیرامن است.", "", null, null);

            try
            {
                var settings = new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null,
                    MaxCharactersInDocument = 200_000
                };

                using var sr = new StringReader(text);
                using var reader = XmlReader.Create(sr, settings);

                bool rootSeen = false;
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element)
                    {
                        if (!rootSeen)
                        {
                            rootSeen = true;
                            if (!reader.LocalName.Equals("svg", StringComparison.OrdinalIgnoreCase))
                                return new(false, "عنصر ریشه فایل SVG معتبر نیست.", "", null, null);
                        }

                        if (!AllowedSvgElements.Contains(reader.LocalName))
                            return new(false, $"تگ غیرمجاز در SVG یافت شد: {reader.LocalName}", "", null, null);

                        if (reader.HasAttributes)
                        {
                            while (reader.MoveToNextAttribute())
                            {
                                var attrName = reader.Name;
                                var attrVal = reader.Value ?? string.Empty;
                                if (attrName.StartsWith("on", StringComparison.OrdinalIgnoreCase) ||
                                    ForbiddenSvgAttributes.Contains(attrName) ||
                                    attrVal.Contains("javascript:", StringComparison.OrdinalIgnoreCase) ||
                                    attrVal.Contains("url(", StringComparison.OrdinalIgnoreCase) && !attrVal.Contains("url(#", StringComparison.OrdinalIgnoreCase))
                                {
                                    return new(false, $"ویژگی غیرمجاز در SVG یافت شد: {attrName}", "", null, null);
                                }
                            }
                            reader.MoveToElement();
                        }
                    }
                }

                return rootSeen
                    ? new(true, null, "image/svg+xml", null, null)
                    : new(false, "فایل SVG معتبر نیست.", "", null, null);
            }
            catch
            {
                return new(false, "ساختار XML فایل SVG نامعتبر است.", "", null, null);
            }
        }

        private static int ReadBigEndianInt32(byte[] buf, int offset)
        {
            return (buf[offset] << 24) | (buf[offset + 1] << 16) | (buf[offset + 2] << 8) | buf[offset + 3];
        }

        private static (int? Width, int? Height) TryReadJpegDimensions(byte[] data)
        {
            int i = 2;
            while (i + 9 < data.Length)
            {
                if (data[i] != 0xFF) { i++; continue; }
                byte marker = data[i + 1];
                if (marker == 0xD8 || marker == 0xD9 || marker == 0x01 || (marker >= 0xD0 && marker <= 0xD7))
                {
                    i += 2;
                    continue;
                }
                int segLen = (data[i + 2] << 8) | data[i + 3];
                if (segLen < 2 || i + 2 + segLen > data.Length) break;

                if (marker == 0xC0 || marker == 0xC1 || marker == 0xC2)
                {
                    int height = (data[i + 5] << 8) | data[i + 6];
                    int width = (data[i + 7] << 8) | data[i + 8];
                    if (width > 0 && height > 0 && width <= 10000 && height <= 10000)
                        return (width, height);
                    break;
                }
                i += 2 + segLen;
            }
            return (null, null);
        }

        public static string NormalizeRobotsTxt(string? content, string sitemapUrl)
        {
            var sb = new StringBuilder();
            var raw = string.IsNullOrWhiteSpace(content)
                ? "User-agent: *\nAllow: /\n"
                : content.Replace("\r\n", "\n").Trim() + "\n";

            sb.Append(raw);

            // Always enforce disallow for admin & account routes
            string[] mandatoryDisallows =
            [
                "/Account/", "/Admin", "/SiteSettings/", "/SeoSettings/",
                "/Services/", "/Guidance/", "/WorkingDays/", "/Faqs/",
                "/NavItems/", "/SeoPages/", "/Media/", "/AuditLogs/", "/Users/"
            ];

            foreach (var d in mandatoryDisallows)
            {
                if (!raw.Contains($"Disallow: {d}", StringComparison.OrdinalIgnoreCase))
                    sb.AppendLine($"Disallow: {d}");
            }

            if (!raw.Contains("Sitemap:", StringComparison.OrdinalIgnoreCase) && IsSafeAbsoluteHttpUrl(sitemapUrl))
            {
                sb.AppendLine();
                sb.AppendLine($"Sitemap: {sitemapUrl.Trim()}");
            }

            return sb.ToString();
        }
    }
}
