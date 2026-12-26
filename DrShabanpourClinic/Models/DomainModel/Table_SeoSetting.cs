using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrShabanpourClinic.Models.DomainModel
{
    [Table("Table_SeoSetting")]
    public class Table_SeoSetting
    {
        [Key]
        public long SeoSettingID { get; set; }

        [Required, StringLength(200)]
        public string SiteTitle { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string MetaDescription { get; set; } = string.Empty;

        [StringLength(150)]
        public string Author { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string RobotsMetaContent { get; set; } = "index, follow, max-snippet:-1, max-image-preview:large, max-video-preview:-1";

        [StringLength(20)]
        public string ThemeColor { get; set; } = "#7B247C";

        [StringLength(150)]
        public string GeoPlacename { get; set; } = "Ahvaz, Khuzestan, Iran";

        [Required, StringLength(300)]
        public string CanonicalUrl { get; set; } = "https://www.dr-shabanpour.ir/";

        // Open Graph
        [StringLength(50)]
        public string OgType { get; set; } = "website";

        [StringLength(20)]
        public string OgLocale { get; set; } = "fa_IR";

        [StringLength(150)]
        public string OgSiteName { get; set; } = string.Empty;

        [StringLength(200)]
        public string OgTitle { get; set; } = string.Empty;

        [StringLength(500)]
        public string OgDescription { get; set; } = string.Empty;

        // Twitter Card
        [StringLength(40)]
        public string TwitterCard { get; set; } = "summary";

        [StringLength(200)]
        public string TwitterTitle { get; set; } = string.Empty;

        [StringLength(500)]
        public string TwitterDescription { get; set; } = string.Empty;

        // Search Console
        [StringLength(200)]
        public string? GoogleSiteVerification { get; set; }

        // Schema.org JSON-LD
        [StringLength(200)]
        public string SchemaClinicName { get; set; } = string.Empty;

        [StringLength(250)]
        public string SchemaAlternateName { get; set; } = string.Empty;

        [StringLength(800)]
        public string SchemaDescription { get; set; } = string.Empty;

        [StringLength(500)]
        public string SchemaMedicalSpecialtiesCsv { get; set; } = string.Empty;

        public double SchemaLatitude { get; set; } = 31.350433050;

        public double SchemaLongitude { get; set; } = 48.686687161;

        [StringLength(200)]
        public string SchemaAreaServedCsv { get; set; } = "اهواز, خوزستان";

        [StringLength(10)]
        public string? SchemaOpeningTime { get; set; }

        [StringLength(10)]
        public string? SchemaClosingTime { get; set; }

        [StringLength(20)]
        public string? SchemaPostalCode { get; set; }

        [StringLength(20)]
        public string? SchemaPriceRange { get; set; }

        [StringLength(2000)]
        public string SchemaSameAsJson { get; set; } = "[]";

        [StringLength(250)]
        public string SchemaReservationName { get; set; } = string.Empty;

        // Robots.txt & Sitemap.xml
        [StringLength(4000)]
        public string RobotsTxtContent { get; set; } = string.Empty;

        [StringLength(20)]
        public string SitemapChangeFreq { get; set; } = "monthly";

        [StringLength(10)]
        public string SitemapPriority { get; set; } = "1.0";

        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? UpdatedByUserId { get; set; }
    }
}
