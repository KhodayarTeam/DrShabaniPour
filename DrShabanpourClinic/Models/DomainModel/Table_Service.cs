using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrShabanpourClinic.Models.DomainModel
{
    [Table("Table_Service")]
    public class Table_Service
    {
        [Key]
        public long ServiceID { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string IconKey { get; set; } = "thyroid";

        [StringLength(400)]
        public string TagsCsv { get; set; } = string.Empty;

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDelete { get; set; }

        public DateTime RegisterDate { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? UserRegisterID { get; set; }
    }
}
