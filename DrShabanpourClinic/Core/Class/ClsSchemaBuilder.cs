using System.Text.Json;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Core.Class
{
    public static class ClsSchemaBuilder
    {
        public static string BuildHomeJsonLd(
            Table_SiteSetting site,
            Table_SeoSetting seo,
            IEnumerable<Table_WorkingDay> workingDays,
            IEnumerable<Table_FaqItem> faqs)
        {
            var baseUrl = NormalizeBaseUrl(seo.CanonicalUrl);
            var ogImageUrl = ToAbsoluteUrl(baseUrl, site.OgImagePath);

            var specialties = SplitCsv(seo.SchemaMedicalSpecialtiesCsv);
            var areas = SplitCsv(seo.SchemaAreaServedCsv)
                .Select(a => new Dictionary<string, object>
                {
                    ["@type"] = a.Contains("خوزستان") || a.Contains("استان") ? "AdministrativeArea" : "City",
                    ["name"] = a
                })
                .ToList();

            var activeDayUris = workingDays
                .Where(w => w.IsActive && !w.IsDelete && !string.IsNullOrWhiteSpace(w.SchemaDayUri))
                .OrderBy(w => w.SortOrder)
                .Select(w => w.SchemaDayUri!.Trim())
                .Distinct()
                .ToList();

            var openingHoursList = new List<Dictionary<string, object>>();
            if (activeDayUris.Count > 0)
            {
                var oh = new Dictionary<string, object>
                {
                    ["@type"] = "OpeningHoursSpecification",
                    ["dayOfWeek"] = activeDayUris
                };
                if (!string.IsNullOrWhiteSpace(seo.SchemaOpeningTime) && !string.IsNullOrWhiteSpace(seo.SchemaClosingTime))
                {
                    oh["opens"] = seo.SchemaOpeningTime.Trim();
                    oh["closes"] = seo.SchemaClosingTime.Trim();
                }
                openingHoursList.Add(oh);
            }

            var telephones = new List<string>();
            if (!string.IsNullOrWhiteSpace(site.PhonePrimary))
                telephones.Add(FormatIranPhoneIntl(site.PhonePrimary));
            if (!string.IsNullOrWhiteSpace(site.PhoneSecondary))
                telephones.Add(FormatIranPhoneIntl(site.PhoneSecondary));

            var address = new Dictionary<string, object>
            {
                ["@type"] = "PostalAddress",
                ["streetAddress"] = site.AddressText.Replace("اهواز،", "").Trim(),
                ["addressLocality"] = "اهواز",
                ["addressRegion"] = "خوزستان",
                ["addressCountry"] = "IR"
            };
            if (!string.IsNullOrWhiteSpace(seo.SchemaPostalCode))
                address["postalCode"] = seo.SchemaPostalCode.Trim();

            var sameAs = ParseStringListJson(seo.SchemaSameAsJson);

            var clinic = new Dictionary<string, object>
            {
                ["@type"] = new[] { "Physician", "MedicalClinic" },
                ["@id"] = $"{baseUrl}#clinic",
                ["name"] = seo.SchemaClinicName,
                ["alternateName"] = seo.SchemaAlternateName,
                ["description"] = seo.SchemaDescription,
                ["url"] = baseUrl,
                ["image"] = ogImageUrl,
                ["medicalSpecialty"] = specialties,
                ["identifier"] = new Dictionary<string, object>
                {
                    ["@type"] = "PropertyValue",
                    ["name"] = "شماره نظام پزشکی",
                    ["value"] = ToAsciiDigits(site.MedicalCouncilId)
                },
                ["telephone"] = telephones,
                ["address"] = address,
                ["geo"] = new Dictionary<string, object>
                {
                    ["@type"] = "GeoCoordinates",
                    ["latitude"] = seo.SchemaLatitude,
                    ["longitude"] = seo.SchemaLongitude
                },
                ["hasMap"] = site.MapExternalUrl,
                ["areaServed"] = areas
            };

            if (!string.IsNullOrWhiteSpace(seo.SchemaPriceRange))
                clinic["priceRange"] = seo.SchemaPriceRange.Trim();

            if (openingHoursList.Count > 0)
                clinic["openingHoursSpecification"] = openingHoursList;

            if (sameAs.Count > 0)
                clinic["sameAs"] = sameAs;

            if (ClsSecurity.IsSafeAbsoluteHttpUrl(site.BookingUrl))
            {
                clinic["potentialAction"] = new Dictionary<string, object>
                {
                    ["@type"] = "ReserveAction",
                    ["target"] = new Dictionary<string, object>
                    {
                        ["@type"] = "EntryPoint",
                        ["urlTemplate"] = site.BookingUrl,
                        ["actionPlatform"] = new[]
                        {
                            "https://schema.org/DesktopWebPlatform",
                            "https://schema.org/MobileWebPlatform"
                        }
                    },
                    ["result"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Reservation",
                        ["name"] = seo.SchemaReservationName
                    }
                };
            }

            var graph = new List<object> { clinic };

            var schemaFaqs = faqs
                .Where(f => f.IsActive && !f.IsDelete && f.ShowInSchema)
                .OrderBy(f => f.SortOrder)
                .Select(f => new Dictionary<string, object>
                {
                    ["@type"] = "Question",
                    ["name"] = f.Question,
                    ["acceptedAnswer"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Answer",
                        ["text"] = f.Answer
                    }
                })
                .ToList();

            if (schemaFaqs.Count > 0)
            {
                graph.Add(new Dictionary<string, object>
                {
                    ["@type"] = "FAQPage",
                    ["mainEntity"] = schemaFaqs
                });
            }

            graph.Add(new Dictionary<string, object>
            {
                ["@type"] = "BreadcrumbList",
                ["itemListElement"] = new[]
                {
                    new Dictionary<string, object>
                    {
                        ["@type"] = "ListItem",
                        ["position"] = 1,
                        ["name"] = $"صفحه اصلی {seo.SchemaClinicName}",
                        ["item"] = baseUrl
                    }
                }
            });

            return ClsSecurity.ToSafeJsonLd(new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@graph"] = graph
            });
        }

        public static string BuildSeoPageJsonLd(Table_SiteSetting site, Table_SeoSetting seo, Table_SeoPage page)
        {
            var baseUrl = NormalizeBaseUrl(seo.CanonicalUrl);
            var pageUrl = !string.IsNullOrWhiteSpace(page.CanonicalOverride) && ClsSecurity.IsSafeAbsoluteHttpUrl(page.CanonicalOverride)
                ? page.CanonicalOverride.Trim()
                : $"{baseUrl}{page.Slug}";

            var graph = new List<object>
            {
                new Dictionary<string, object>
                {
                    ["@type"] = "MedicalWebPage",
                    ["@id"] = $"{pageUrl}#webpage",
                    ["url"] = pageUrl,
                    ["name"] = page.MetaTitle,
                    ["description"] = page.MetaDescription,
                    ["inLanguage"] = "fa-IR",
                    ["about"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}#clinic"
                    },
                    ["dateModified"] = page.UpdatedDate.ToString("yyyy-MM-dd")
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "BreadcrumbList",
                    ["itemListElement"] = new[]
                    {
                        new Dictionary<string, object>
                        {
                            ["@type"] = "ListItem",
                            ["position"] = 1,
                            ["name"] = seo.SchemaClinicName,
                            ["item"] = baseUrl
                        },
                        new Dictionary<string, object>
                        {
                            ["@type"] = "ListItem",
                            ["position"] = 2,
                            ["name"] = page.Title,
                            ["item"] = pageUrl
                        }
                    }
                }
            };

            return ClsSecurity.ToSafeJsonLd(new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@graph"] = graph
            });
        }

        public static string NormalizeBaseUrl(string? canonicalUrl)
        {
            if (string.IsNullOrWhiteSpace(canonicalUrl) || !ClsSecurity.IsSafeAbsoluteHttpUrl(canonicalUrl))
                return "https://www.dr-shabanpour.ir/";

            var trimmed = canonicalUrl.Trim();
            return trimmed.EndsWith('/') ? trimmed : trimmed + "/";
        }

        public static string ToAbsoluteUrl(string baseUrl, string? pathOrUrl)
        {
            if (string.IsNullOrWhiteSpace(pathOrUrl)) return baseUrl;
            if (ClsSecurity.IsSafeAbsoluteHttpUrl(pathOrUrl)) return pathOrUrl.Trim();
            var rel = pathOrUrl.Trim().TrimStart('/');
            return $"{NormalizeBaseUrl(baseUrl)}{rel}";
        }

        public static List<string> SplitCsv(string? csv)
        {
            if (string.IsNullOrWhiteSpace(csv)) return new();
            return csv.Split([',', '،'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();
        }

        public static List<string> ParseStringListJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new();
            try
            {
                var list = JsonSerializer.Deserialize<List<string>>(json) ?? new();
                return list.Where(ClsSecurity.IsSafeAbsoluteHttpUrl).Distinct().ToList();
            }
            catch
            {
                return new();
            }
        }

        public static string ToAsciiDigits(string? input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return input
                .Replace('۰', '0').Replace('۱', '1').Replace('۲', '2').Replace('۳', '3').Replace('۴', '4')
                .Replace('۵', '5').Replace('۶', '6').Replace('۷', '7').Replace('۸', '8').Replace('۹', '9');
        }

        private static string FormatIranPhoneIntl(string phone)
        {
            var digits = new string(ToAsciiDigits(phone).Where(char.IsDigit).ToArray());
            if (digits.StartsWith("0") && digits.Length > 1)
                return "+98-" + digits[1..];
            if (digits.StartsWith("98"))
                return "+" + digits;
            return digits;
        }
    }
}
