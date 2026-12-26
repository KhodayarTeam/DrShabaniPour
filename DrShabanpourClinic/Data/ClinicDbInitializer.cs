using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Data
{
    public class ClinicDbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbInitializer>>();

            // Create database and tables if not yet created; supports future migrations seamlessly if Migrations folder exists.
            var hasMigrations = context.Database.GetMigrations().Any();
            if (hasMigrations)
            {
                await context.Database.MigrateAsync();
            }
            else
            {
                await context.Database.EnsureCreatedAsync();
            }

            await SeedRolesAsync(roleManager);
            var adminUser = await SeedAdminUserAsync(userManager, configuration, env, logger);
            await SeedSiteSettingsAsync(context, adminUser?.Id);
            await SeedSeoSettingsAsync(context, adminUser?.Id);
            await SeedNavigationAsync(context, adminUser?.Id);
            await SeedServicesAsync(context, adminUser?.Id);
            await SeedGuidanceAsync(context, adminUser?.Id);
            await SeedWorkingDaysAsync(context, adminUser?.Id);
            await SeedFaqsAsync(context, adminUser?.Id);
            await SeedSeoPagesAsync(context, adminUser?.Id);
            await SeedInitialMediaAsync(context, adminUser?.Id);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = ["Admin", "Editor"];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private static async Task<ApplicationUser?> SeedAdminUserAsync(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            IWebHostEnvironment env,
            ILogger logger)
        {
            var existingAdmins = await userManager.GetUsersInRoleAsync("Admin");
            if (existingAdmins.Count > 0)
                return existingAdmins[0];

            var userName = configuration["AdminSeed:UserName"]?.Trim();
            if (string.IsNullOrWhiteSpace(userName)) userName = "admin";

            var email = configuration["AdminSeed:Email"]?.Trim();
            if (string.IsNullOrWhiteSpace(email)) email = "admin@dr-shabanpour.ir";

            var password = configuration["AdminSeed:Password"];
            bool isGenerated = false;
            if (string.IsNullOrWhiteSpace(password))
            {
                password = ClsSecurity.GenerateStrongPassword(16);
                isGenerated = true;
            }

            var user = await userManager.FindByNameAsync(userName);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = "مدیر سایت مطب دکتر شعبان‌پور فولادی",
                    MustChangePassword = true,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    logger.LogError("Failed to seed initial admin user: {Errors}",
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                    return null;
                }

                await userManager.AddToRoleAsync(user, "Admin");

                if (isGenerated)
                {
                    // Stored outside wwwroot so it is NEVER web-accessible, and deleted automatically on first password change.
                    var appDataDir = Path.Combine(env.ContentRootPath, "App_Data");
                    Directory.CreateDirectory(appDataDir);
                    var bootstrapPath = Path.Combine(appDataDir, "initial-admin-credentials.txt");
                    var content = new StringBuilder()
                        .AppendLine("=== Initial Admin Credentials (DELETE / CHANGE IMMEDIATELY) ===")
                        .AppendLine($"Login URL: /Account/Login")
                        .AppendLine($"Username:  {userName}")
                        .AppendLine($"Password:  {password}")
                        .AppendLine($"Created:   {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
                        .AppendLine("Note: You will be forced to change this password upon first login.")
                        .ToString();
                    await File.WriteAllTextAsync(bootstrapPath, content, new UTF8Encoding(true));
                    logger.LogWarning("Initial admin user created. One-time credentials saved outside wwwroot at {Path}", bootstrapPath);
                }
            }

            return user;
        }

        private static async Task SeedSiteSettingsAsync(ClinicDbContext context, string? userId)
        {
            if (await context.Table_SiteSettings.AnyAsync()) return;

            context.Table_SiteSettings.Add(new Table_SiteSetting
            {
                BrandTitle = "دکتر مریم شعبان‌پور فولادی",
                BrandSubtitle = "فوق تخصص غدد و متابولیسم • اهواز",
                HeaderCallButtonText = "تماس با مطب",
                HeaderBookButtonText = "نوبت اینترنتی",
                MedicalCouncilId = "۱۱۵۷۴۹",
                HeroCityBadge = "اهواز • کیانپارس",
                HeroTitlePrefix = "دکتر",
                HeroTitleHighlight = "مریم شعبان‌پور فولادی",
                HeroSpecialtyFirst = "متخصص بیماری‌های داخلی",
                HeroSpecialtySecond = "فوق تخصص غدد و متابولیسم",
                HeroDescription = "تشخیص دقیق، درمان علمی و پایش مستمر اختلالات تیروئید، دیابت، بیماری‌های هورمونی و متابولیک و مشکلات داخلی بزرگسالان؛ با رویکردی مبتنی بر جدیدترین دستورالعمل‌های پزشکی در شهر اهواز.",
                HeroPrimaryCtaText = "دریافت نوبت اینترنتی (Nobat.ir)",
                HeroSecondaryCtaText = "آدرس مطب و تلفن",
                HeroScheduleSummary = "شنبه، دوشنبه، چهارشنبه (صبح‌ها)",
                SummaryCardTitle = "دکتر مریم شعبان‌پور فولادی",
                SummaryCardSubtitle = "فوق تخصص غدد و متابولیسم",
                SummaryCardBookButtonText = "رزرو آنلاین در سامانه Nobat.ir",
                PhonePrimary = "06133385813",
                PhonePrimaryDisplay = "۰۶۱-۳۳۳۸۵۸۱۳",
                PhoneSecondary = "09962367196",
                PhoneSecondaryDisplay = "۰۹۹۶-۲۳۶-۷۱۹۶",
                AddressText = "اهواز، کیانپارس، خیابان ۱۳ غربی، فاز یک، پلاک ۶۲، ساختمان نگار، طبقه دوم",
                AddressShortCaption = "کیانپارس، خیابان ۱۳ غربی، فاز یک، پلاک ۶۲، ساختمان نگار",
                BookingDomain = "Nobat.ir",
                BookingUrl = "https://nobat.ir/doctor/%D8%AF%DA%A9%D8%AA%D8%B1-%D9%85%D8%B1%DB%8C%D9%85-%D8%B4%D8%B9%D8%A8%D8%A7%D9%86-%D9%BE%D9%88%D8%B1-%D9%81%D9%88%D9%84%D8%A7%D8%AF%DB%8C-%D8%A7%D9%87%D9%88%D8%A7%D8%B2/dr-shabaan/",
                PortraitImagePath = "/images/dr-fouladi.jpg",
                PortraitAltText = "دکتر مریم شعبان‌پور فولادی - متخصص بیماری‌های داخلی و فوق تخصص غدد و متابولیسم در اهواز",
                PortraitWidth = 82,
                PortraitHeight = 96,
                OgImagePath = "/images/dr-fouladi.jpg",
                OgImageAltText = "دکتر مریم شعبان‌پور فولادی - فوق تخصص غدد و متابولیسم در اهواز",
                FaviconIcoPath = "/favicon.ico",
                FaviconSvgPath = "/favicon.svg",
                AppleTouchIconPath = "/apple-touch-icon.png",
                ServicesKicker = "حوزه‌های تخصصی",
                ServicesTitle = "خدمات تخصصی غدد، متابولیسم و بیماری‌های داخلی",
                ServicesSubtitle = "بررسی دقیق آزمایش‌ها، تصویربرداری‌های غدد و تنظیم برنامه درمانی شخصی‌سازی‌شده برای کنترل بلندمدت بیماری‌ها و ارتقای کیفیت زندگی بیماران.",
                PediatricNoticeTitle = "توجه ویژه والدین گرامی:",
                PediatricNoticeText = "جهت بیماری‌های غدد کودکان از جمله رشد و بلوغ کودکان به فوق تخصص غدد اطفال مراجعه فرمایید.",
                ShowPediatricNotice = true,
                GuidanceKicker = "راهنمای بیماران",
                GuidanceTitle = "چه زمانی مراجعه به فوق تخصص غدد توصیه می‌شود؟",
                GuidanceSubtitle = "بسیاری از اختلالات غدد درون‌ریز با علائم تدریجی آغاز می‌شوند؛ تشخیص به‌موقع، روند درمان را بسیار ساده‌تر و مؤثرتر می‌کند.",
                SymptomsCardTitle = "علائم شایع نیازمند بررسی تخصصی",
                SymptomsCardDescription = "در صورت تجربه هر یک از نشانه‌های زیر، مشاوره تخصصی و آزمایش‌های هدفمند توصیه می‌شود:",
                TipsCardTitle = "نکات کاربردی پیش از مراجعه به مطب",
                TipsCardDescription = "همراه داشتن سوابق پزشکی کمک می‌کند در همان جلسه اول ارزیابی دقیق‌تری انجام شود:",
                BookingKicker = "برنامه مطب و رزرو",
                BookingTitle = "روزهای کاری و نوبت‌دهی اینترنتی",
                BookingSubtitle = "برای جلوگیری از معطلی در مطب، می‌توانید به‌صورت آنلاین از طریق سامانه Nobat.ir نوبت خود را ثبت نمایید.",
                ScheduleCardTitle = "روزهای پذیرش در مطب",
                ScheduleCardSubtitle = "مطب دکتر مریم شعبان‌پور فولادی در روزهای زیر آماده ویزیت بیماران گرامی است:",
                ScheduleCallLabel = "هماهنگی تلفنی و استعلام ساعت دقیق پذیرش",
                BookingCardTitle = "نوبت‌دهی اینترنتی",
                BookingCardSubtitle = "ثبت سریع نوبت ویزیت از طریق پروفایل رسمی پزشک در سامانه نوبت‌دهی:",
                BookingCardPlatformLabel = "سامانه نوبت‌دهی رسمی",
                BookingCardBadgeText = "پاسخگویی آنلاین",
                BookingCardNoticeText = "توجه: این مطب ویژه بزرگسالان است؛ جهت بیماری‌های غدد کودکان از جمله رشد و بلوغ کودکان به فوق تخصص غدد اطفال مراجعه فرمایید.",
                BookingCardPrimaryBtnText = "ورود به صفحه نوبت‌دهی",
                BookingCardSecondaryBtnText = "تماس مستقیم با مطب",
                FaqKicker = "پرسش‌های پرتکرار",
                FaqTitle = "سوالات متداول بیماران",
                ContactKicker = "نشانی و دسترسی",
                ContactTitle = "آدرس مطب در اهواز",
                ContactSubtitle = "واقع در یکی از مسیرهای دسترس‌پذیر کیانپارس اهواز، ساختمان نگار:",
                MapEmbedUrl = "https://www.openstreetmap.org/export/embed.html?bbox=48.6817,31.3469,48.6917,31.3539&layer=mapnik&marker=31.350433050,48.686687161",
                MapEmbedTitle = "موقعیت مطب دکتر مریم شعبان‌پور فولادی در کیانپارس اهواز",
                MapExternalUrl = "https://nshn.ir/?lat=31.350433050&lng=48.686687161",
                MapButtonText = "مسیریابی روی نقشه نشان",
                MapSecondaryButtonText = "باز کردن موقعیت در نشان",
                FooterBrandTitle = "دکتر مریم شعبان‌پور فولادی",
                FooterSubtitlePrefix = "متخصص بیماری‌های داخلی | فوق تخصص غدد و متابولیسم — شماره نظام پزشکی:",
                ShowSeoPagesInFooter = false,
                MobileStickyBookText = "نوبت اینترنتی",
                MobileStickyCallText = "تماس با مطب",
                ShowServicesSection = true,
                ShowGuidanceSection = true,
                ShowBookingSection = true,
                ShowFaqSection = true,
                ShowContactSection = true,
                UpdatedDate = DateTime.UtcNow,
                UpdatedByUserId = userId
            });

            await context.SaveChangesAsync();
        }

        private static async Task SeedSeoSettingsAsync(ClinicDbContext context, string? userId)
        {
            if (await context.Table_SeoSettings.AnyAsync()) return;

            var sameAs = new[]
            {
                "https://nobat.ir/doctor/%D8%AF%DA%A9%D8%AA%D8%B1-%D9%85%D8%B1%DB%8C%D9%85-%D8%B4%D8%B9%D8%A8%D8%A7%D9%86-%D9%BE%D9%88%D8%B1-%D9%81%D9%88%D9%84%D8%A7%D8%AF%DB%8C-%D8%A7%D9%87%D9%88%D8%A7%D8%B2/dr-shabaan/"
            };

            context.Table_SeoSettings.Add(new Table_SeoSetting
            {
                SiteTitle = "دکتر مریم شعبان‌پور فولادی | فوق تخصص غدد و متابولیسم و متخصص داخلی در اهواز",
                MetaDescription = "مطب دکتر مریم شعبان‌پور فولادی، فوق تخصص غدد درون‌ریز و متابولیسم و متخصص بیماری‌های داخلی در اهواز (کیانپارس). درمان تیروئید، دیابت و اختلالات هورمونی؛ نوبت‌دهی اینترنتی در Nobat.ir.",
                Author = "دکتر مریم شعبان‌پور فولادی",
                RobotsMetaContent = "index, follow, max-snippet:-1, max-image-preview:large, max-video-preview:-1",
                ThemeColor = "#7B247C",
                GeoPlacename = "Ahvaz, Khuzestan, Iran",
                CanonicalUrl = "https://www.dr-shabanpour.ir/",
                OgType = "website",
                OgLocale = "fa_IR",
                OgSiteName = "مطب دکتر مریم شعبان‌پور فولادی",
                OgTitle = "دکتر مریم شعبان‌پور فولادی | فوق تخصص غدد و متابولیسم در اهواز",
                OgDescription = "متخصص بیماری‌های داخلی و فوق تخصص غدد و متابولیسم در اهواز (کیانپارس، خیابان ۱۳ غربی). نوبت‌دهی آنلاین در Nobat.ir و تماس با مطب: ۰۶۱-۳۳۳۸۵۸۱۳",
                TwitterCard = "summary",
                TwitterTitle = "دکتر مریم شعبان‌پور فولادی | فوق تخصص غدد و متابولیسم در اهواز",
                TwitterDescription = "درمان تخصصی بیماری‌های تیروئید، دیابت، اختلالات هورمونی و بیماری‌های داخلی در کیانپارس اهواز. نوبت‌دهی از طریق Nobat.ir",
                GoogleSiteVerification = "hEuhZ16kCLWNtaC7HIQt_0vOPf0LFTm2rsn7ls9RGFg",
                SchemaClinicName = "مطب دکتر مریم شعبان‌پور فولادی",
                SchemaAlternateName = "دکتر مریم شعبان پور فولادی - فوق تخصص غدد و متابولیسم",
                SchemaDescription = "مطب تخصصی بیماری‌های داخلی و فوق تخصص غدد درون‌ریز و متابولیسم در کیانپارس اهواز؛ تشخیص و درمان بیماری‌های تیروئید، دیابت، پوکی استخوان و اختلالات هورمونی.",
                SchemaMedicalSpecialtiesCsv = "https://schema.org/Endocrine, https://schema.org/InternalMedicine",
                SchemaLatitude = 31.350433050,
                SchemaLongitude = 48.686687161,
                SchemaAreaServedCsv = "اهواز, خوزستان",
                SchemaSameAsJson = JsonSerializer.Serialize(sameAs),
                SchemaReservationName = "نوبت ویزیت اینترنتی مطب دکتر مریم شعبان‌پور فولادی",
                RobotsTxtContent = "User-agent: *\nAllow: /\n\nSitemap: https://www.dr-shabanpour.ir/sitemap.xml\n",
                SitemapChangeFreq = "monthly",
                SitemapPriority = "1.0",
                UpdatedDate = DateTime.UtcNow,
                UpdatedByUserId = userId
            });

            await context.SaveChangesAsync();
        }

        private static async Task SeedNavigationAsync(ClinicDbContext context, string? userId)
        {
            if (await context.Table_NavItems.AnyAsync()) return;

            var bookingUrl = "https://nobat.ir/doctor/%D8%AF%DA%A9%D8%AA%D8%B1-%D9%85%D8%B1%DB%8C%D9%85-%D8%B4%D8%B9%D8%A8%D8%A7%D9%86-%D9%BE%D9%88%D8%B1-%D9%81%D9%88%D9%84%D8%A7%D8%AF%DB%8C-%D8%A7%D9%87%D9%88%D8%A7%D8%B2/dr-shabaan/";

            context.Table_NavItems.AddRange(
                // Header Desktop
                new Table_NavItem { Location = (int)NavLocation.HeaderDesktop, Title = "حوزه‌های درمان", Url = "#services", SortOrder = 1, IsActive = true, UserRegisterID = userId },
                new Table_NavItem { Location = (int)NavLocation.HeaderDesktop, Title = "زمان مراجعه", Url = "#guidance", SortOrder = 2, IsActive = true, UserRegisterID = userId },
                new Table_NavItem { Location = (int)NavLocation.HeaderDesktop, Title = "نوبت‌دهی و ساعات کاری", Url = "#booking", SortOrder = 3, IsActive = true, UserRegisterID = userId },
                new Table_NavItem { Location = (int)NavLocation.HeaderDesktop, Title = "سوالات متداول", Url = "#faq", SortOrder = 4, IsActive = true, UserRegisterID = userId },
                new Table_NavItem { Location = (int)NavLocation.HeaderDesktop, Title = "آدرس و تماس", Url = "#contact", SortOrder = 5, IsActive = true, UserRegisterID = userId },
                // Mobile Drawer
                new Table_NavItem { Location = (int)NavLocation.MobileDrawer, Title = "حوزه‌های تخصصی درمان", Url = "#services", SortOrder = 1, IsActive = true, UserRegisterID = userId },
                new Table_NavItem { Location = (int)NavLocation.MobileDrawer, Title = "چه زمانی مراجعه کنیم؟", Url = "#guidance", SortOrder = 2, IsActive = true, UserRegisterID = userId },
                new Table_NavItem { Location = (int)NavLocation.MobileDrawer, Title = "نوبت‌دهی و روزهای کاری", Url = "#booking", SortOrder = 3, IsActive = true, UserRegisterID = userId },
                new Table_NavItem { Location = (int)NavLocation.MobileDrawer, Title = "سوالات متداول", Url = "#faq", SortOrder = 4, IsActive = true, UserRegisterID = userId },
                new Table_NavItem { Location = (int)NavLocation.MobileDrawer, Title = "آدرس مطب و تلفن", Url = "#contact", SortOrder = 5, IsActive = true, UserRegisterID = userId },
                // Footer
                new Table_NavItem { Location = (int)NavLocation.Footer, Title = "حوزه‌های درمان", Url = "#services", SortOrder = 1, IsActive = true, UserRegisterID = userId },
                new Table_NavItem { Location = (int)NavLocation.Footer, Title = "ساعات کاری", Url = "#booking", SortOrder = 2, IsActive = true, UserRegisterID = userId },
                new Table_NavItem { Location = (int)NavLocation.Footer, Title = "آدرس مطب", Url = "#contact", SortOrder = 3, IsActive = true, UserRegisterID = userId },
                new Table_NavItem { Location = (int)NavLocation.Footer, Title = "Nobat.ir", Url = bookingUrl, OpenInNewTab = true, SortOrder = 4, IsActive = true, UserRegisterID = userId }
            );

            await context.SaveChangesAsync();
        }

        private static async Task SeedServicesAsync(ClinicDbContext context, string? userId)
        {
            if (await context.Table_Services.AnyAsync()) return;

            context.Table_Services.AddRange(
                new Table_Service
                {
                    IconKey = "thyroid",
                    Title = "بیماری‌های تیروئید",
                    Description = "تشخیص و درمان کم‌کاری و پرکاری تیروئید، گواتر، گره‌های (ندول) تیروئید، تیروئیدیت هاشیموتو و مراقبت ویژه اختلالات تیروئید پیش از بارداری و در دوران بارداری.",
                    TagsCsv = "کم‌کاری و پرکاری, ندول تیروئید, تیروئید بارداری",
                    SortOrder = 1,
                    IsActive = true,
                    UserRegisterID = userId
                },
                new Table_Service
                {
                    IconKey = "diabetes",
                    Title = "دیابت و کنترل قند خون",
                    Description = "مدیریت جامع دیابت نوع ۱ و نوع ۲، پیش‌دیابت و دیابت بارداری؛ تنظیم دوز داروهای خوراکی و انسولین و پیشگیری از عوارض چشمی، کلیوی و عصبی دیابت.",
                    TagsCsv = "دیابت نوع ۱ و ۲, تنظیم انسولین, دیابت بارداری",
                    SortOrder = 2,
                    IsActive = true,
                    UserRegisterID = userId
                },
                new Table_Service
                {
                    IconKey = "hormone",
                    Title = "اختلالات هورمونی و غدد",
                    Description = "ارزیابی و درمان اختلالات غدد فوق‌کلیوی (آدرنال)، هیپوفیز، پرمویی (هیرسوتیسم)، نامنظمی قاعدگی، سندرم تخمدان پلی‌کیستیک (PCOS) و مشکلات هورمونی.",
                    TagsCsv = "PCOS, هیپوفیز و آدرنال, تنظیم هورمون",
                    SortOrder = 3,
                    IsActive = true,
                    UserRegisterID = userId
                },
                new Table_Service
                {
                    IconKey = "bone",
                    Title = "پوکی استخوان و متابولیسم کلسیم",
                    Description = "تشخیص و درمان استئوپروز (پوکی استخوان)، کمبود شدید ویتامین D، اختلالات غدد پاراتیروئید و تنظیم کلسیم و فسفر خون برای پیشگیری از شکستگی استخوان‌ها.",
                    TagsCsv = "سنجش تراکم استخوان, پاراتیروئید, ویتامین D",
                    SortOrder = 4,
                    IsActive = true,
                    UserRegisterID = userId
                },
                new Table_Service
                {
                    IconKey = "metabolism",
                    Title = "متابولیسم، چاقی و چربی خون",
                    Description = "بررسی علل غددی اضافه وزن یا کاهش وزن بی‌دلیل، درمان اختلالات چربی خون (کلسترول و تری‌گلیسیرید)، کبد چرب مرتبط با متابولیسم و سندرم متابولیک.",
                    TagsCsv = "سندرم متابولیک, چربی خون, مدیریت وزن",
                    SortOrder = 5,
                    IsActive = true,
                    UserRegisterID = userId
                },
                new Table_Service
                {
                    IconKey = "internal",
                    Title = "بیماری‌های داخلی بزرگسالان",
                    Description = "کنترل پرفشاری خون (به ویژه فشار خون مقاوم یا با منشأ غددی)، بررسی کم‌خونی‌ها، چکاپ‌های دوره‌ای سلامت و پیگیری بیماری‌های مزمن داخلی.",
                    TagsCsv = "فشار خون, چکاپ داخلی, پایش دوره‌ای",
                    SortOrder = 6,
                    IsActive = true,
                    UserRegisterID = userId
                }
            );

            await context.SaveChangesAsync();
        }

        private static async Task SeedGuidanceAsync(ClinicDbContext context, string? userId)
        {
            if (await context.Table_GuidanceItems.AnyAsync()) return;

            context.Table_GuidanceItems.AddRange(
                // Symptoms
                new Table_GuidanceItem { GroupType = (int)GuidanceGroupType.Symptom, MarkerText = "✓", Text = "خستگی مداوم، خواب‌آلودگی یا بی‌قراری، تپش قلب و تعریق غیرعادی", SortOrder = 1, IsActive = true, UserRegisterID = userId },
                new Table_GuidanceItem { GroupType = (int)GuidanceGroupType.Symptom, MarkerText = "✓", Text = "افزایش یا کاهش وزن ناگهانی بدون تغییر محسوس در رژیم غذایی", SortOrder = 2, IsActive = true, UserRegisterID = userId },
                new Table_GuidanceItem { GroupType = (int)GuidanceGroupType.Symptom, MarkerText = "✓", Text = "تشنگی بیش از حد، تکرر ادرار یا بالا بودن قند خون در آزمایش‌های روتین", SortOrder = 3, IsActive = true, UserRegisterID = userId },
                new Table_GuidanceItem { GroupType = (int)GuidanceGroupType.Symptom, MarkerText = "✓", Text = "ریزش موی شدید، خشکی پوست، احساس سرما یا گرمای غیرمعمول", SortOrder = 4, IsActive = true, UserRegisterID = userId },
                new Table_GuidanceItem { GroupType = (int)GuidanceGroupType.Symptom, MarkerText = "✓", Text = "تورم در ناحیه جلوی گردن، نامنظمی قاعدگی یا سابقه خانوادگی بیماری‌های تیروئید و دیابت", SortOrder = 5, IsActive = true, UserRegisterID = userId },
                // Pre-Visit Tips
                new Table_GuidanceItem { GroupType = (int)GuidanceGroupType.PreVisitTip, MarkerText = "۱", Text = "نسخه کاغذی یا فایل آزمایش‌های خون و سونوگرافی‌های ۶ ماه اخیر را همراه داشته باشید.", SortOrder = 1, IsActive = true, UserRegisterID = userId },
                new Table_GuidanceItem { GroupType = (int)GuidanceGroupType.PreVisitTip, MarkerText = "۲", Text = "نام و دوز دقیق تمام داروهای مصرفی (به‌ویژه قرص تیروئید، داروهای دیابت و مکمل‌ها) را یادداشت کنید.", SortOrder = 2, IsActive = true, UserRegisterID = userId },
                new Table_GuidanceItem { GroupType = (int)GuidanceGroupType.PreVisitTip, MarkerText = "۳", Text = "بیماران دیابتی دفترچه یا ثبت مقادیر قند خون روزانه (ناشتا و ۲ ساعت پس از غذا) را به همراه بیاورند.", SortOrder = 3, IsActive = true, UserRegisterID = userId },
                new Table_GuidanceItem { GroupType = (int)GuidanceGroupType.PreVisitTip, MarkerText = "۴", Text = "پیش از حضور در مطب، حتماً از طریق Nobat.ir یا تلفن‌های مطب زمان نوبت خود را هماهنگ کنید.", SortOrder = 4, IsActive = true, UserRegisterID = userId }
            );

            await context.SaveChangesAsync();
        }

        private static async Task SeedWorkingDaysAsync(ClinicDbContext context, string? userId)
        {
            if (await context.Table_WorkingDays.AnyAsync()) return;

            context.Table_WorkingDays.AddRange(
                new Table_WorkingDay { DayName = "شنبه", SchemaDayUri = "https://schema.org/Saturday", ShiftText = "نوبت صبح", SortOrder = 1, IsActive = true, UserRegisterID = userId },
                new Table_WorkingDay { DayName = "دوشنبه", SchemaDayUri = "https://schema.org/Monday", ShiftText = "نوبت صبح", SortOrder = 2, IsActive = true, UserRegisterID = userId },
                new Table_WorkingDay { DayName = "چهارشنبه", SchemaDayUri = "https://schema.org/Wednesday", ShiftText = "نوبت صبح", SortOrder = 3, IsActive = true, UserRegisterID = userId }
            );

            await context.SaveChangesAsync();
        }

        private static async Task SeedFaqsAsync(ClinicDbContext context, string? userId)
        {
            if (await context.Table_FaqItems.AnyAsync()) return;

            context.Table_FaqItems.AddRange(
                new Table_FaqItem
                {
                    Question = "چگونه می‌توانم از مطب دکتر شعبان‌پور فولادی نوبت بگیرم؟",
                    Answer = "نوبت‌دهی اینترنتی از طریق سامانه Nobat.ir (صفحه اختصاصی پزشک) انجام می‌شود. همچنین در صورت نیاز به راهنمایی یا هماهنگی، می‌توانید با شماره‌های ۰۶۱-۳۳۳۸۵۸۱۳ یا ۰۹۹۶-۲۳۶-۷۱۹۶ تماس بگیرید.",
                    IsExpandedDefault = true,
                    ShowInSchema = true,
                    SortOrder = 1,
                    IsActive = true,
                    UserRegisterID = userId
                },
                new Table_FaqItem
                {
                    Question = "آیا انجام آزمایش تیروئید نیاز به ناشتایی دارد؟",
                    Answer = "به‌طور معمول آزمایش‌های تیروئید (مانند TSH و تی۴ آزاد) به‌تنهایی نیاز به ناشتایی ندارند؛ اما اگر هم‌زمان آزمایش قند خون ناشتا یا چربی خون نیز درخواست شده باشد، ناشتایی ضروری است. درباره مصرف قرص لووتیروکسین در صبح روز آزمایش طبق نظر پزشک عمل کنید.",
                    ShowInSchema = true,
                    SortOrder = 2,
                    IsActive = true,
                    UserRegisterID = userId
                },
                new Table_FaqItem
                {
                    Question = "روزهای حضور پزشک در مطب کیانپارس کدام روزهاست؟",
                    Answer = "مطب در روزهای شنبه، دوشنبه و چهارشنبه در نوبت صبح فعال است.",
                    ShowInSchema = true,
                    SortOrder = 3,
                    IsActive = true,
                    UserRegisterID = userId
                },
                new Table_FaqItem
                {
                    Question = "برای اولین ویزیت چه مدارکی را همراه داشته باشم؟",
                    Answer = "همراه داشتن آزمایش‌های خون قبلی، گزارش سونوگرافی تیروئید یا سنجش تراکم استخوان، و فهرست دقیق داروهایی که در حال حاضر مصرف می‌کنید، روند تشخیص و تنظیم دارو را بسیار دقیق‌تر و سریع‌تر می‌کند.",
                    ShowInSchema = true,
                    SortOrder = 4,
                    IsActive = true,
                    UserRegisterID = userId
                },
                new Table_FaqItem
                {
                    Question = "آیا بیماری‌های غدد کودکان، رشد و بلوغ نیز در این مطب ویزیت می‌شود؟",
                    Answer = "خیر؛ خدمات مطب ویژه بزرگسالان است. جهت بیماری‌های غدد کودکان از جمله رشد و بلوغ کودکان به فوق تخصص غدد اطفال مراجعه فرمایید.",
                    ShowInSchema = true,
                    SortOrder = 5,
                    IsActive = true,
                    UserRegisterID = userId
                }
            );

            await context.SaveChangesAsync();
        }

        private static async Task SeedSeoPagesAsync(ClinicDbContext context, string? userId)
        {
            if (await context.Table_SeoPages.AnyAsync()) return;

            // Pre-created as UNPUBLISHED drafts so homepage and sitemap stay 100% unchanged until admin reviews & publishes them.
            context.Table_SeoPages.AddRange(
                new Table_SeoPage
                {
                    Slug = "thyroid-ahvaz",
                    Title = "بیماری‌های تیروئید در اهواز",
                    MetaTitle = "درمان بیماری‌های تیروئید در اهواز | دکتر مریم شعبان‌پور فولادی",
                    MetaDescription = "تشخیص و درمان تخصصی کم‌کاری، پرکاری، گره (ندول) و تیروئید بارداری در کیانپارس اهواز توسط دکتر مریم شعبان‌پور فولادی فوق تخصص غدد و متابولیسم.",
                    Kicker = "تخصص تیروئید",
                    H1Title = "تشخیص و درمان بیماری‌های تیروئید در اهواز",
                    Summary = "راهنمای مراجعه، علائم شایع و مراقبت‌های تخصصی کم‌کاری، پرکاری و ندول‌های تیروئید بزرگسالان.",
                    ContentHtml = "<p>محتوای تخصصی درباره تشخیص و درمان بیماری‌های تیروئید پس از بررسی و تکمیل توسط پزشک از پنل مدیریت منتشر خواهد شد.</p><h2>چه زمانی باید به فوق تخصص غدد مراجعه کرد؟</h2><ul><li>تغییر ناگهانی وزن یا خستگی مداوم</li><li>تپش قلب، تعریق غیرعادی یا لرزش دست</li><li>مشاهده گره یا تورم در ناحیه گردن</li></ul>",
                    IsPublished = false,
                    ShowInFooter = false,
                    SortOrder = 1,
                    UpdatedByUserId = userId
                },
                new Table_SeoPage
                {
                    Slug = "diabetes-ahvaz",
                    Title = "دیابت و کنترل قند خون در اهواز",
                    MetaTitle = "متخصص کنترل دیابت و قند خون در اهواز | دکتر مریم شعبان‌پور فولادی",
                    MetaDescription = "مدیریت جامع دیابت نوع ۱ و ۲، پیش‌دیابت و دیابت بارداری و تنظیم انسولین در کیانپارس اهواز.",
                    Kicker = "دیابت و قند خون",
                    H1Title = "مدیریت و درمان تخصصی دیابت در اهواز",
                    Summary = "برنامه پایش قند خون، تنظیم داروها و انسولین و پیشگیری از عوارض بلندمدت دیابت.",
                    ContentHtml = "<p>محتوای تخصصی درباره مدیریت دیابت نوع ۱ و ۲، پیش‌دیابت و دیابت بارداری آماده تکمیل و انتشار است.</p>",
                    IsPublished = false,
                    ShowInFooter = false,
                    SortOrder = 2,
                    UpdatedByUserId = userId
                },
                new Table_SeoPage
                {
                    Slug = "pcos-hormones-ahvaz",
                    Title = "اختلالات هورمونی و PCOS در اهواز",
                    MetaTitle = "درمان اختلالات هورمونی و تنبلی تخمدان (PCOS) در اهواز | دکتر فولادی",
                    MetaDescription = "بررسی و درمان اختلالات هورمونی بزرگسالان، PCOS، هیپوفیز و آدرنال در کیانپارس اهواز.",
                    Kicker = "اختلالات هورمونی",
                    H1Title = "ارزیابی و درمان اختلالات هورمونی و PCOS در اهواز",
                    Summary = "پایش تخصصی سندرم تخمدان پلی‌کیستیک، هیرسوتیسم و اختلالات آدرنال و هیپوفیز.",
                    ContentHtml = "<p>محتوای تخصصی درباره اختلالات هورمونی بزرگسالان آماده تکمیل و انتشار است.</p>",
                    IsPublished = false,
                    ShowInFooter = false,
                    SortOrder = 3,
                    UpdatedByUserId = userId
                },
                new Table_SeoPage
                {
                    Slug = "osteoporosis-ahvaz",
                    Title = "درمان پوکی استخوان در اهواز",
                    MetaTitle = "تشخیص و درمان پوکی استخوان در اهواز | دکتر مریم شعبان‌پور فولادی",
                    MetaDescription = "بررسی سنجش تراکم استخوان، کمبود ویتامین D، پاراتیروئید و درمان استئوپروز در کیانپارس اهواز.",
                    Kicker = "پوکی استخوان",
                    H1Title = "تشخیص و درمان پوکی استخوان و متابولیسم کلسیم در اهواز",
                    Summary = "ارزیابی تراکم استخوان، اختلالات پاراتیروئید و تنظیم کلسیم و ویتامین D.",
                    ContentHtml = "<p>محتوای تخصصی درباره پوکی استخوان و سلامت متابولیک استخوان آماده تکمیل و انتشار است.</p>",
                    IsPublished = false,
                    ShowInFooter = false,
                    SortOrder = 4,
                    UpdatedByUserId = userId
                }
            );

            await context.SaveChangesAsync();
        }

        private static async Task SeedInitialMediaAsync(ClinicDbContext context, string? userId)
        {
            if (await context.Table_MediaFiles.AnyAsync()) return;

            context.Table_MediaFiles.AddRange(
                new Table_MediaFile
                {
                    Purpose = (int)MediaPurpose.Portrait,
                    OriginalFileName = "dr-fouladi.jpg",
                    StoredFileName = "dr-fouladi.jpg",
                    RelativeUrl = "/images/dr-fouladi.jpg",
                    ContentType = "image/jpeg",
                    FileSizeBytes = 12781,
                    Width = 228,
                    Height = 284,
                    UploadedByUserId = userId
                },
                new Table_MediaFile
                {
                    Purpose = (int)MediaPurpose.FaviconIco,
                    OriginalFileName = "favicon.ico",
                    StoredFileName = "favicon.ico",
                    RelativeUrl = "/favicon.ico",
                    ContentType = "image/x-icon",
                    FileSizeBytes = 3864,
                    UploadedByUserId = userId
                },
                new Table_MediaFile
                {
                    Purpose = (int)MediaPurpose.FaviconSvg,
                    OriginalFileName = "favicon.svg",
                    StoredFileName = "favicon.svg",
                    RelativeUrl = "/favicon.svg",
                    ContentType = "image/svg+xml",
                    FileSizeBytes = 858,
                    UploadedByUserId = userId
                },
                new Table_MediaFile
                {
                    Purpose = (int)MediaPurpose.AppleTouchIcon,
                    OriginalFileName = "apple-touch-icon.png",
                    StoredFileName = "apple-touch-icon.png",
                    RelativeUrl = "/apple-touch-icon.png",
                    ContentType = "image/png",
                    FileSizeBytes = 8297,
                    Width = 180,
                    Height = 180,
                    UploadedByUserId = userId
                }
            );

            await context.SaveChangesAsync();
        }
    }
}
