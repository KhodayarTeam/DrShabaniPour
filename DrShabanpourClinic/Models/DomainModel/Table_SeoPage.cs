using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrShabanpourClinic.Models.DomainModel
{
    [Table("Table_SeoPage")]
    public class Table_SeoPage
    {
        [Key]
        public long SeoPageID { get; set; }

        [Required, StringLength(100)]
        public string Slug { get; set; } = string.Empty;

        [Required, StringLength(160)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string MetaTitle { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string MetaDescription { get; set; } = string.Empty;

        [StringLength(80)]
        public string Kicker { get; set; } = "خدمات تخصصی";

        [Required, StringLength(200)]
        public string H1Title { get; set; } = string.Empty;

        [StringLength(600)]
        public string Summary { get; set; } = string.Empty;

        [Required]
        public string ContentHtml { get; set; } = string.Empty;

        [StringLength(300)]
        public string? CanonicalOverride { get; set; }

        public bool ShowInFooter { get; set; }

        public bool IsPublished { get; set; }

        public int SortOrder { get; set; }

        public bool IsDelete { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? UpdatedByUserId { get; set; }
    }
}
