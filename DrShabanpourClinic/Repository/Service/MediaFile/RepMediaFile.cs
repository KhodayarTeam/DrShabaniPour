using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.AuditLog;
using DrShabanpourClinic.Repository.Interface.MediaFile;
using DrShabanpourClinic.Repository.Interface.SiteCache;

namespace DrShabanpourClinic.Repository.Service.MediaFile
{
    public class RepMediaFile : IMediaFile
    {
        private readonly ClinicDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ISiteCache _siteCache;
        private readonly IAuditLog _auditLog;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClsUser _clsUser = new();

        private const long MaxImageBytes = 2 * 1024 * 1024; // 2 MB
        private const long MaxIconBytes = 512 * 1024;       // 512 KB

        public RepMediaFile(ClinicDbContext context, IWebHostEnvironment env, ISiteCache siteCache, IAuditLog auditLog, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _env = env;
            _siteCache = siteCache;
            _auditLog = auditLog;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<Table_MediaFile>> GetAllAsync() =>
            await _context.Table_MediaFiles.AsNoTracking()
                .Where(x => !x.IsDelete)
                .OrderByDescending(x => x.UploadedDate)
                .ToListAsync();

        public async Task<(SaveChangesResult.Result Result, string? ErrorMessage, Table_MediaFile? File)> UploadAsync(IFormFile file, MediaPurpose purpose)
        {
            if (file == null || file.Length == 0)
                return (SaveChangesResult.Result.Error_IsNull, "فایلی انتخاب نشده است.", null);

            bool isIcon = purpose is MediaPurpose.FaviconIco or MediaPurpose.FaviconSvg or MediaPurpose.AppleTouchIcon;
            long maxBytes = isIcon ? MaxIconBytes : MaxImageBytes;
            if (file.Length > maxBytes)
                return (SaveChangesResult.Result.Error, $"حجم فایل نباید بیشتر از {(isIcon ? "۵۱۲ کیلوبایت" : "۲ مگابایت")} باشد.", null);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext))
                return (SaveChangesResult.Result.Error, "فایل فاقد پسوند معتبر است.", null);

            byte[] bytes;
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                bytes = ms.ToArray();
            }

            var validation = ClsSecurity.ValidateAndInspectImage(bytes, ext);
            if (!validation.IsValid)
                return (SaveChangesResult.Result.Error, validation.ErrorMessage, null);

            var uploadsDir = Path.GetFullPath(Path.Combine(_env.WebRootPath, "uploads"));
            Directory.CreateDirectory(uploadsDir);

            var storedFileName = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.GetFullPath(Path.Combine(uploadsDir, storedFileName));
            if (!fullPath.StartsWith(uploadsDir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                return (SaveChangesResult.Result.Error, "مسیر ذخیره‌سازی نامعتبر است.", null);

            await File.WriteAllBytesAsync(fullPath, bytes);

            var media = new Table_MediaFile
            {
                Purpose = (int)purpose,
                OriginalFileName = ClsSecurity.Truncate(Path.GetFileName(file.FileName), 200),
                StoredFileName = storedFileName,
                RelativeUrl = $"/uploads/{storedFileName}",
                ContentType = validation.DetectedContentType,
                FileSizeBytes = bytes.Length,
                Width = validation.Width,
                Height = validation.Height,
                UploadedByUserId = _clsUser.GetUserId(_httpContextAccessor),
                UploadedDate = DateTime.UtcNow
            };

            _context.Table_MediaFiles.Add(media);
            await _context.SaveChangesAsync();

            if (purpose != MediaPurpose.General)
            {
                await ApplyPurposeToSiteSettingAsync(media, purpose);
            }

            await _auditLog.LogAsync(AuditActionType.Upload, nameof(Table_MediaFile), media.MediaFileID.ToString(), $"آپلود فایل امن: {media.OriginalFileName} ({media.ContentType})");
            return (SaveChangesResult.Result.Save, null, media);
        }

        public async Task<SaveChangesResult.Result> AssignToPurposeAsync(long mediaFileId, MediaPurpose purpose)
        {
            var media = await _context.Table_MediaFiles.FirstOrDefaultAsync(x => x.MediaFileID == mediaFileId && !x.IsDelete);
            if (media == null) return SaveChangesResult.Result.NotFound;

            media.Purpose = (int)purpose;
            await ApplyPurposeToSiteSettingAsync(media, purpose);
            await _context.SaveChangesAsync();
            await _auditLog.LogAsync(AuditActionType.Update, nameof(Table_MediaFile), media.MediaFileID.ToString(), $"تخصیص تصویر «{media.OriginalFileName}» به نقش {purpose}");
            return SaveChangesResult.Result.Save;
        }

        public async Task<SaveChangesResult.Result> DeleteAsync(long mediaFileId)
        {
            var media = await _context.Table_MediaFiles.FirstOrDefaultAsync(x => x.MediaFileID == mediaFileId && !x.IsDelete);
            if (media == null) return SaveChangesResult.Result.NotFound;

            var site = await _context.Table_SiteSettings.OrderBy(x => x.SiteSettingID).FirstOrDefaultAsync();
            if (site != null && (
                site.PortraitImagePath == media.RelativeUrl ||
                site.OgImagePath == media.RelativeUrl ||
                site.FaviconIcoPath == media.RelativeUrl ||
                site.FaviconSvgPath == media.RelativeUrl ||
                site.AppleTouchIconPath == media.RelativeUrl))
            {
                return SaveChangesResult.Result.Error; // Currently in use
            }

            media.IsDelete = true;
            await _context.SaveChangesAsync();

            // Physically remove only files inside /uploads/ (never touch built-in /images/ or root icons)
            if (media.RelativeUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
            {
                var uploadsDir = Path.GetFullPath(Path.Combine(_env.WebRootPath, "uploads"));
                var fullPath = Path.GetFullPath(Path.Combine(uploadsDir, media.StoredFileName));
                if (fullPath.StartsWith(uploadsDir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath))
                {
                    try { File.Delete(fullPath); } catch { }
                }
            }

            await _auditLog.LogAsync(AuditActionType.Delete, nameof(Table_MediaFile), media.MediaFileID.ToString(), $"حذف فایل: {media.OriginalFileName}");
            return SaveChangesResult.Result.Save;
        }

        private async Task ApplyPurposeToSiteSettingAsync(Table_MediaFile media, MediaPurpose purpose)
        {
            var site = await _context.Table_SiteSettings.OrderBy(x => x.SiteSettingID).FirstOrDefaultAsync();
            if (site == null) return;

            switch (purpose)
            {
                case MediaPurpose.Portrait:
                    site.PortraitImagePath = media.RelativeUrl;
                    break;
                case MediaPurpose.OgImage:
                    site.OgImagePath = media.RelativeUrl;
                    break;
                case MediaPurpose.FaviconIco:
                    site.FaviconIcoPath = media.RelativeUrl;
                    break;
                case MediaPurpose.FaviconSvg:
                    site.FaviconSvgPath = media.RelativeUrl;
                    break;
                case MediaPurpose.AppleTouchIcon:
                    site.AppleTouchIconPath = media.RelativeUrl;
                    break;
            }

            site.UpdatedDate = DateTime.UtcNow;
            site.UpdatedByUserId = _clsUser.GetUserId(_httpContextAccessor);
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
        }
    }
}
