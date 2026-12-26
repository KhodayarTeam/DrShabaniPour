using AngleSharp.Dom;
using Ganss.Xss;

namespace DrShabanpourClinic.Core.Class
{
    public static class ClsHtmlSanitizer
    {
        private static readonly HtmlSanitizer Sanitizer = BuildSanitizer();

        private static HtmlSanitizer BuildSanitizer()
        {
            var s = new HtmlSanitizer();
            s.AllowedTags.Clear();
            foreach (var tag in new[]
            {
                "p", "h2", "h3", "h4", "ul", "ol", "li",
                "strong", "b", "em", "i", "br", "hr",
                "blockquote", "a", "table", "thead", "tbody", "tr", "th", "td", "span", "div"
            })
            {
                s.AllowedTags.Add(tag);
            }

            s.AllowedAttributes.Clear();
            foreach (var attr in new[] { "href", "title", "target", "rel", "class", "dir", "colspan", "rowspan" })
            {
                s.AllowedAttributes.Add(attr);
            }

            s.AllowedSchemes.Clear();
            s.AllowedSchemes.Add("http");
            s.AllowedSchemes.Add("https");
            s.AllowedSchemes.Add("mailto");
            s.AllowedSchemes.Add("tel");

            s.AllowedCssProperties.Clear();
            s.AllowDataAttributes = false;
            s.KeepChildNodes = true;

            s.PostProcessNode += (_, e) =>
            {
                if (e.Node is IElement el && el.TagName.Equals("A", StringComparison.OrdinalIgnoreCase))
                {
                    var href = el.GetAttribute("href") ?? string.Empty;
                    if (!ClsSecurity.IsSafeUrl(href))
                    {
                        el.RemoveAttribute("href");
                    }

                    if (el.GetAttribute("target")?.Equals("_blank", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        el.SetAttribute("rel", "noopener noreferrer");
                    }
                }
            };

            return s;
        }

        public static string Sanitize(string? html)
        {
            if (string.IsNullOrWhiteSpace(html)) return string.Empty;
            return Sanitizer.Sanitize(html);
        }
    }
}
