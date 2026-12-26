using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrShabanpourClinic.Models.DomainModel
{
    [Table("Table_MediaFile")]
    public class Table_MediaFile
    {
        [Key]
        public long MediaFileID { get; set; }

        /// <summary>0=General, 1=Portrait, 2=OgImage, 3=FaviconIco, 4=FaviconSvg, 5=AppleTouchIcon</summary>
        public int Purpose { get; set; }

        [Required, StringLength(260)]
        public string OriginalFileName { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string StoredFileName { get; set; } = string.Empty;

        [Required, StringLength(300)]
        public string RelativeUrl { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string ContentType { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        public int? Width { get; set; }

        public int? Height { get; set; }

        [StringLength(450)]
        public string? UploadedByUserId { get; set; }

        public DateTime UploadedDate { get; set; } = DateTime.UtcNow;

        public bool IsDelete { get; set; }
    }
}
