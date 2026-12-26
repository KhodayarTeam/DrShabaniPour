using System.ComponentModel.DataAnnotations;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Models.ViewModel.Admin
{
    public class DashboardViewModel
    {
        public int ServicesCount { get; set; }
        public int ActiveServicesCount { get; set; }
        public int GuidanceCount { get; set; }
        public int WorkingDaysCount { get; set; }
        public int FaqsCount { get; set; }
        public int NavItemsCount { get; set; }
        public int SeoPagesCount { get; set; }
        public int PublishedSeoPagesCount { get; set; }
        public int MediaFilesCount { get; set; }
        public int UsersCount { get; set; }
        public int FailedLoginsLast24h { get; set; }
        public DateTime? LastSiteUpdate { get; set; }
        public DateTime? LastSeoUpdate { get; set; }
        public string CanonicalUrl { get; set; } = string.Empty;
        public bool HasGoogleVerification { get; set; }
        public bool HasOpeningHours { get; set; }
        public bool HasPostalCode { get; set; }
        public bool HasSameAsLinks { get; set; }
        public List<Table_AuditLog> RecentAuditLogs { get; set; } = new();
    }

    public class SeoSettingViewModel
    {
        public Table_SeoSetting Setting { get; set; } = new();

        [Display(Name = "لینک‌های sameAs (هر خط یک لینک https)")]
        public string SameAsLines { get; set; } = string.Empty;

        public string PreviewJsonLd { get; set; } = string.Empty;
    }

    public class AuditLogListViewModel
    {
        public List<Table_AuditLog> Items { get; set; } = new();
        public string? Search { get; set; }
        public int? ActionTypeFilter { get; set; }
        public bool? SuccessFilter { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 30;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }

    public class UserListItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool MustChangePassword { get; set; }
        public bool IsLockedOut { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }

    public class CreateUserViewModel
    {
        [Required(ErrorMessage = "نام و نام خانوادگی الزامی است.")]
        [StringLength(120)]
        [Display(Name = "نام و نام خانوادگی")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "نام کاربری الزامی است.")]
        [RegularExpression(@"^[a-zA-Z0-9._\-]{4,60}$", ErrorMessage = "نام کاربری فقط شامل حروف انگلیسی، عدد، نقطه، خط تیره و زیرخط (۴ تا ۶۰ کاراکتر) باشد.")]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "ایمیل الزامی است.")]
        [EmailAddress(ErrorMessage = "فرمت ایمیل معتبر نیست.")]
        [StringLength(160)]
        [Display(Name = "ایمیل")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "نقش کاربری الزامی است.")]
        [Display(Name = "نقش")]
        public string Role { get; set; } = "Editor";

        [Required(ErrorMessage = "رمز عبور اولیه الزامی است.")]
        [StringLength(128, MinimumLength = 10, ErrorMessage = "رمز عبور باید حداقل ۱۰ کاراکتر باشد.")]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور اولیه")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "اجبار به تغییر رمز در اولین ورود")]
        public bool MustChangePassword { get; set; } = true;
    }

    public class ResetUserPasswordViewModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز عبور جدید الزامی است.")]
        [StringLength(128, MinimumLength = 10, ErrorMessage = "رمز عبور باید حداقل ۱۰ کاراکتر باشد.")]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور جدید")]
        public string NewPassword { get; set; } = string.Empty;

        [Display(Name = "اجبار به تغییر رمز در اولین ورود")]
        public bool MustChangePassword { get; set; } = true;
    }

    public class MediaUploadViewModel
    {
        public List<Table_MediaFile> Items { get; set; } = new();
        public int Purpose { get; set; }
        public Table_SiteSetting CurrentSiteSetting { get; set; } = new();
    }
}
