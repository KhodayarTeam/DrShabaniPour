using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrShabanpourClinic.Models.DomainModel
{
    [Table("Table_WorkingDay")]
    public class Table_WorkingDay
    {
        [Key]
        public long WorkingDayID { get; set; }

        [Required, StringLength(50)]
        public string DayName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? SchemaDayUri { get; set; }

        [Required, StringLength(80)]
        public string ShiftText { get; set; } = string.Empty;

        [StringLength(10)]
        public string? OpenTime { get; set; }

        [StringLength(10)]
        public string? CloseTime { get; set; }

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDelete { get; set; }

        public DateTime RegisterDate { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? UserRegisterID { get; set; }
    }
}
