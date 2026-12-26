namespace DrShabanpourClinic.Models.PublicModel
{
    public record ServiceIconOption(string Key, string Label, string SvgHtml);

    public static class ServiceIconCatalog
    {
        public static readonly IReadOnlyList<ServiceIconOption> Icons =
        [
            new("thyroid", "تیروئید",
                """<svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M9 7C7.5 4 4.5 4 3.5 7C2.5 10 3.5 16 6.5 17C8.5 17.5 9.5 15 10 13H14C14.5 15 15.5 17.5 17.5 17C20.5 16 21.5 10 20.5 7C19.5 4 16.5 4 15 7C14 8.8 10 8.8 9 7Z" /></svg>"""),
            new("diabetes", "دیابت / قند خون",
                """<svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"><path d="M12 2.5C12 2.5 6 9.5 6 14a6 6 0 0 0 12 0c0-4.5-6-11.5-6-11.5z" /><path d="M10 15h4M12 13v4" /></svg>"""),
            new("hormone", "اختلالات هورمونی",
                """<svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"><circle cx="12" cy="12" r="4" /><path d="M12 3v2M12 19v2M3 12h2M19 12h2M5.6 5.6l1.4 1.4M17 17l1.4 1.4M18.4 5.6L17 7M7 17l-1.4 1.4" /></svg>"""),
            new("bone", "پوکی استخوان / کلسیم",
                """<svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17 6a2.5 2.5 0 0 0-4.2 1.8L8.8 11.8A2.5 2.5 0 1 0 6 16a2.5 2.5 0 0 0 2.2-1.2l4-4A2.5 2.5 0 1 0 17 6z" /></svg>"""),
            new("metabolism", "متابولیسم / چربی خون",
                """<svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"><path d="M4 18L9 13L13 16L20 8" /><path d="M16 8H20V12" /></svg>"""),
            new("internal", "بیماری‌های داخلی",
                """<svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"><path d="M12 21s-7-4.5-7-10.2A4.3 4.3 0 0 1 12 7a4.3 4.3 0 0 1 7 3.8C19 16.5 12 21 12 21z" /><path d="M8.5 12h2l1.2-2.2 1.6 4 1.2-1.8h1" /></svg>"""),
            new("checkup", "چکاپ و پایش",
                """<svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M9 11l3 3L22 4" /><path d="M21 12v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11" /></svg>""")
        ];

        private static readonly Dictionary<string, string> Map =
            Icons.ToDictionary(x => x.Key, x => x.SvgHtml, StringComparer.OrdinalIgnoreCase);

        public static string GetSvg(string? key)
        {
            if (!string.IsNullOrWhiteSpace(key) && Map.TryGetValue(key, out var svg))
                return svg;
            return Icons[0].SvgHtml;
        }
    }
}
