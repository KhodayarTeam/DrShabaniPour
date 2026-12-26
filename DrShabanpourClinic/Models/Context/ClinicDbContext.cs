using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Models.Context
{
    public class ClinicDbContext : IdentityDbContext<ApplicationUser>
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options)
        {
        }

        public virtual DbSet<Table_SiteSetting> Table_SiteSettings { get; set; }
        public virtual DbSet<Table_SeoSetting> Table_SeoSettings { get; set; }
        public virtual DbSet<Table_Service> Table_Services { get; set; }
        public virtual DbSet<Table_GuidanceItem> Table_GuidanceItems { get; set; }
        public virtual DbSet<Table_WorkingDay> Table_WorkingDays { get; set; }
        public virtual DbSet<Table_FaqItem> Table_FaqItems { get; set; }
        public virtual DbSet<Table_NavItem> Table_NavItems { get; set; }
        public virtual DbSet<Table_SeoPage> Table_SeoPages { get; set; }
        public virtual DbSet<Table_MediaFile> Table_MediaFiles { get; set; }
        public virtual DbSet<Table_AuditLog> Table_AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Table_SeoPage>(entity =>
            {
                entity.HasIndex(e => e.Slug)
                    .IsUnique()
                    .HasFilter("[IsDelete] = 0");
                entity.HasIndex(e => new { e.IsPublished, e.IsDelete, e.SortOrder });
            });

            modelBuilder.Entity<Table_Service>()
                .HasIndex(e => new { e.IsActive, e.IsDelete, e.SortOrder });

            modelBuilder.Entity<Table_GuidanceItem>()
                .HasIndex(e => new { e.GroupType, e.IsActive, e.IsDelete, e.SortOrder });

            modelBuilder.Entity<Table_WorkingDay>()
                .HasIndex(e => new { e.IsActive, e.IsDelete, e.SortOrder });

            modelBuilder.Entity<Table_FaqItem>()
                .HasIndex(e => new { e.IsActive, e.IsDelete, e.SortOrder });

            modelBuilder.Entity<Table_NavItem>()
                .HasIndex(e => new { e.Location, e.IsActive, e.IsDelete, e.SortOrder });

            modelBuilder.Entity<Table_AuditLog>(entity =>
            {
                entity.HasIndex(e => e.CreatedDate);
                entity.HasIndex(e => new { e.ActionType, e.CreatedDate });
            });

            modelBuilder.Entity<Table_MediaFile>()
                .HasIndex(e => new { e.Purpose, e.IsDelete });
        }
    }
}
