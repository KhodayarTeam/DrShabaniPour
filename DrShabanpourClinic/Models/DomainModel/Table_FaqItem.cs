using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrShabanpourClinic.Models.DomainModel
{
    [Table("Table_FaqItem")]
    public class Table_FaqItem
    {
        [Key]
        public long FaqItemID { get; set; }

        [Required, StringLength(400)]
        public string Question { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Answer { get; set; } = string.Empty;

        public bool ShowInSchema { get; set; } = true;

        public bool IsExpandedDefault { get; set; }

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDelete { get; set; }

        public DateTime RegisterDate { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? UserRegisterID { get; set; }
    }
}
