using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrShabanpourClinic.Models.DomainModel
{
    [Table("Table_GuidanceItem")]
    public class Table_GuidanceItem
    {
        [Key]
        public long GuidanceItemID { get; set; }

        /// <summary>1 = Symptom, 2 = PreVisitTip</summary>
        public int GroupType { get; set; }

        [Required, StringLength(500)]
        public string Text { get; set; } = string.Empty;

        [StringLength(10)]
        public string MarkerText { get; set; } = "✓";

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDelete { get; set; }

        public DateTime RegisterDate { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? UserRegisterID { get; set; }
    }
}
