using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrShabanpourClinic.Models.DomainModel
{
    [Table("Table_AuditLog")]
    public class Table_AuditLog
    {
        [Key]
        public long AuditLogID { get; set; }

        [StringLength(450)]
        public string? UserId { get; set; }

        [Required, StringLength(120)]
        public string UserName { get; set; } = "system";

        public int ActionType { get; set; }

        [Required, StringLength(100)]
        public string EntityName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? EntityId { get; set; }

        [Required, StringLength(600)]
        public string Summary { get; set; } = string.Empty;

        [StringLength(64)]
        public string? IpAddress { get; set; }

        [StringLength(300)]
        public string? UserAgent { get; set; }

        public bool IsSuccess { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
