using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrShabanpourClinic.Models.DomainModel
{
    [Table("Table_NavItem")]
    public class Table_NavItem
    {
        [Key]
        public long NavItemID { get; set; }

        /// <summary>1 = HeaderDesktop, 2 = MobileDrawer, 3 = Footer</summary>
        public int Location { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(600)]
        public string Url { get; set; } = string.Empty;

        public bool OpenInNewTab { get; set; }

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDelete { get; set; }

        public DateTime RegisterDate { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? UserRegisterID { get; set; }
    }
}
