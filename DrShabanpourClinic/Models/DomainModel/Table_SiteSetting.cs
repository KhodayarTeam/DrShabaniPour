using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrShabanpourClinic.Models.DomainModel
{
    [Table("Table_SiteSetting")]
    public class Table_SiteSetting
    {
        [Key]
        public long SiteSettingID { get; set; }

        // Brand / Header
        [Required, StringLength(150)]
        public string BrandTitle { get; set; } = string.Empty;

        [StringLength(180)]
        public string BrandSubtitle { get; set; } = string.Empty;

        [StringLength(80)]
        public string HeaderCallButtonText { get; set; } = string.Empty;

        [StringLength(80)]
        public string HeaderBookButtonText { get; set; } = string.Empty;

        // Hero Section
        [Required, StringLength(50)]
        public string MedicalCouncilId { get; set; } = string.Empty;

        [StringLength(80)]
        public string HeroCityBadge { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string HeroTitlePrefix { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string HeroTitleHighlight { get; set; } = string.Empty;

        [StringLength(150)]
        public string HeroSpecialtyFirst { get; set; } = string.Empty;

        [StringLength(150)]
        public string HeroSpecialtySecond { get; set; } = string.Empty;

        [StringLength(1000)]
        public string HeroDescription { get; set; } = string.Empty;

        [StringLength(120)]
        public string HeroPrimaryCtaText { get; set; } = string.Empty;

        [StringLength(120)]
        public string HeroSecondaryCtaText { get; set; } = string.Empty;

        [StringLength(150)]
        public string HeroScheduleSummary { get; set; } = string.Empty;

        // Quick Info Card (Aside)
        [StringLength(150)]
        public string SummaryCardTitle { get; set; } = string.Empty;

        [StringLength(220)]
        public string SummaryCardSubtitle { get; set; } = string.Empty;

        [StringLength(120)]
        public string SummaryCardBookButtonText { get; set; } = string.Empty;

        // Contact & Clinic Details
        [Required, StringLength(30)]
        public string PhonePrimary { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string PhonePrimaryDisplay { get; set; } = string.Empty;

        [StringLength(30)]
        public string PhoneSecondary { get; set; } = string.Empty;

        [StringLength(30)]
        public string PhoneSecondaryDisplay { get; set; } = string.Empty;

        [Required, StringLength(400)]
        public string AddressText { get; set; } = string.Empty;

        [StringLength(250)]
        public string AddressShortCaption { get; set; } = string.Empty;

        // Online Booking (Nobat.ir)
        [StringLength(100)]
        public string BookingDomain { get; set; } = string.Empty;

        [Required, StringLength(600)]
        public string BookingUrl { get; set; } = string.Empty;

        // Media Assets
        [Required, StringLength(300)]
        public string PortraitImagePath { get; set; } = "/images/dr-fouladi.jpg";

        [StringLength(300)]
        public string PortraitAltText { get; set; } = string.Empty;

        public int PortraitWidth { get; set; } = 82;

        public int PortraitHeight { get; set; } = 96;

        [Required, StringLength(300)]
        public string OgImagePath { get; set; } = "/images/dr-fouladi.jpg";

        [StringLength(300)]
        public string OgImageAltText { get; set; } = string.Empty;

        [StringLength(300)]
        public string FaviconIcoPath { get; set; } = "/favicon.ico";

        [StringLength(300)]
        public string FaviconSvgPath { get; set; } = "/favicon.svg";

        [StringLength(300)]
        public string AppleTouchIconPath { get; set; } = "/apple-touch-icon.png";

        // Services Section
        [StringLength(80)]
        public string ServicesKicker { get; set; } = string.Empty;

        [StringLength(200)]
        public string ServicesTitle { get; set; } = string.Empty;

        [StringLength(600)]
        public string ServicesSubtitle { get; set; } = string.Empty;

        [StringLength(150)]
        public string PediatricNoticeTitle { get; set; } = string.Empty;

        [StringLength(500)]
        public string PediatricNoticeText { get; set; } = string.Empty;

        public bool ShowPediatricNotice { get; set; } = true;

        // Guidance Section
        [StringLength(80)]
        public string GuidanceKicker { get; set; } = string.Empty;

        [StringLength(200)]
        public string GuidanceTitle { get; set; } = string.Empty;

        [StringLength(600)]
        public string GuidanceSubtitle { get; set; } = string.Empty;

        [StringLength(180)]
        public string SymptomsCardTitle { get; set; } = string.Empty;

        [StringLength(400)]
        public string SymptomsCardDescription { get; set; } = string.Empty;

        [StringLength(180)]
        public string TipsCardTitle { get; set; } = string.Empty;

        [StringLength(400)]
        public string TipsCardDescription { get; set; } = string.Empty;

        // Booking Section
        [StringLength(80)]
        public string BookingKicker { get; set; } = string.Empty;

        [StringLength(200)]
        public string BookingTitle { get; set; } = string.Empty;

        [StringLength(600)]
        public string BookingSubtitle { get; set; } = string.Empty;

        [StringLength(150)]
        public string ScheduleCardTitle { get; set; } = string.Empty;

        [StringLength(300)]
        public string ScheduleCardSubtitle { get; set; } = string.Empty;

        [StringLength(180)]
        public string ScheduleCallLabel { get; set; } = string.Empty;

        [StringLength(150)]
        public string BookingCardTitle { get; set; } = string.Empty;

        [StringLength(300)]
        public string BookingCardSubtitle { get; set; } = string.Empty;

        [StringLength(120)]
        public string BookingCardPlatformLabel { get; set; } = string.Empty;

        [StringLength(80)]
        public string BookingCardBadgeText { get; set; } = string.Empty;

        [StringLength(400)]
        public string BookingCardNoticeText { get; set; } = string.Empty;

        [StringLength(120)]
        public string BookingCardPrimaryBtnText { get; set; } = string.Empty;

        [StringLength(120)]
        public string BookingCardSecondaryBtnText { get; set; } = string.Empty;

        // FAQ Section
        [StringLength(80)]
        public string FaqKicker { get; set; } = string.Empty;

        [StringLength(200)]
        public string FaqTitle { get; set; } = string.Empty;

        // Contact & Map Section
        [StringLength(80)]
        public string ContactKicker { get; set; } = string.Empty;

        [StringLength(200)]
        public string ContactTitle { get; set; } = string.Empty;

        [StringLength(400)]
        public string ContactSubtitle { get; set; } = string.Empty;

        [StringLength(600)]
        public string MapEmbedUrl { get; set; } = string.Empty;

        [StringLength(400)]
        public string MapEmbedTitle { get; set; } = string.Empty;

        [StringLength(400)]
        public string MapExternalUrl { get; set; } = string.Empty;

        [StringLength(120)]
        public string MapButtonText { get; set; } = string.Empty;

        [StringLength(120)]
        public string MapSecondaryButtonText { get; set; } = string.Empty;

        // Footer & Sticky Mobile Bar
        [StringLength(150)]
        public string FooterBrandTitle { get; set; } = string.Empty;

        [StringLength(300)]
        public string FooterSubtitlePrefix { get; set; } = string.Empty;

        public bool ShowSeoPagesInFooter { get; set; } = false;

        [StringLength(80)]
        public string MobileStickyBookText { get; set; } = string.Empty;

        [StringLength(80)]
        public string MobileStickyCallText { get; set; } = string.Empty;

        // Visibility Toggles
        public bool ShowServicesSection { get; set; } = true;
        public bool ShowGuidanceSection { get; set; } = true;
        public bool ShowBookingSection { get; set; } = true;
        public bool ShowFaqSection { get; set; } = true;
        public bool ShowContactSection { get; set; } = true;

        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? UpdatedByUserId { get; set; }
    }
}
