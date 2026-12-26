using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DrShabanpourClinic.Models.DomainModel
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        public bool MustChangePassword { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? LastLoginDate { get; set; }

        public DateTime? LastPasswordChangeDate { get; set; }
    }
}
