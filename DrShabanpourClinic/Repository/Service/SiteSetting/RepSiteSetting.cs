using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.AuditLog;
using DrShabanpourClinic.Repository.Interface.SiteCache;
using DrShabanpourClinic.Repository.Interface.SiteSetting;

namespace DrShabanpourClinic.Repository.Service.SiteSetting
{
    public class RepSiteSetting : ISiteSetting
    {
        private readonly ClinicDbContext _context;
        private readonly ISiteCache _siteCache;
        private readonly IAuditLog _auditLog;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClsUser _clsUser = new();

        public RepSiteSetting(ClinicDbContext context, ISiteCache siteCache, IAuditLog auditLog, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _siteCache = siteCache;
            _auditLog = auditLog;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Table_SiteSetting> GetAsync()
        {
            return await _context.Table_SiteSettings.AsNoTracking()
                       .OrderBy(x => x.SiteSettingID)
                       .FirstOrDefaultAsync()
                   ?? new Table_SiteSetting();
        }

        public async Task<SaveChangesResult.Result> UpdateAsync(Table_SiteSetting model)
        {
            var entity = await _context.Table_SiteSettings.OrderBy(x => x.SiteSettingID).FirstOrDefaultAsync();
            if (entity == null) return SaveChangesResult.Result.NotFound;

            // Validate URLs strictly
            if (!ClsSecurity.IsSafeAbsoluteHttpUrl(model.BookingUrl) ||
                !ClsSecurity.IsSafeAbsoluteHttpUrl(model.MapExternalUrl) ||
                (!string.IsNullOrWhiteSpace(model.MapEmbedUrl) && !ClsSecurity.IsAllowedMapEmbedUrl(model.MapEmbedUrl)))
            {
                return SaveChangesResult.Result.Error;
            }

            entity.BrandTitle = model.BrandTitle.Trim();
            entity.BrandSubtitle = model.BrandSubtitle?.Trim() ?? string.Empty;
            entity.HeaderCallButtonText = model.HeaderCallButtonText?.Trim() ?? string.Empty;
            entity.HeaderBookButtonText = model.HeaderBookButtonText?.Trim() ?? string.Empty;

            entity.MedicalCouncilId = model.MedicalCouncilId.Trim();
            entity.HeroCityBadge = model.HeroCityBadge?.Trim() ?? string.Empty;
            entity.HeroTitlePrefix = model.HeroTitlePrefix.Trim();
            entity.HeroTitleHighlight = model.HeroTitleHighlight.Trim();
            entity.HeroSpecialtyFirst = model.HeroSpecialtyFirst?.Trim() ?? string.Empty;
            entity.HeroSpecialtySecond = model.HeroSpecialtySecond?.Trim() ?? string.Empty;
            entity.HeroDescription = model.HeroDescription?.Trim() ?? string.Empty;
            entity.HeroPrimaryCtaText = model.HeroPrimaryCtaText?.Trim() ?? string.Empty;
            entity.HeroSecondaryCtaText = model.HeroSecondaryCtaText?.Trim() ?? string.Empty;
            entity.HeroScheduleSummary = model.HeroScheduleSummary?.Trim() ?? string.Empty;

            entity.SummaryCardTitle = model.SummaryCardTitle?.Trim() ?? string.Empty;
            entity.SummaryCardSubtitle = model.SummaryCardSubtitle?.Trim() ?? string.Empty;
            entity.SummaryCardBookButtonText = model.SummaryCardBookButtonText?.Trim() ?? string.Empty;

            entity.PhonePrimary = model.PhonePrimary.Trim();
            entity.PhonePrimaryDisplay = model.PhonePrimaryDisplay.Trim();
            entity.PhoneSecondary = model.PhoneSecondary?.Trim() ?? string.Empty;
            entity.PhoneSecondaryDisplay = model.PhoneSecondaryDisplay?.Trim() ?? string.Empty;
            entity.AddressText = model.AddressText.Trim();
            entity.AddressShortCaption = model.AddressShortCaption?.Trim() ?? string.Empty;
            entity.BookingDomain = model.BookingDomain?.Trim() ?? string.Empty;
            entity.BookingUrl = model.BookingUrl.Trim();

            if (ClsSecurity.IsSafeUrl(model.PortraitImagePath)) entity.PortraitImagePath = model.PortraitImagePath.Trim();
            entity.PortraitAltText = model.PortraitAltText?.Trim() ?? string.Empty;
            entity.PortraitWidth = Math.Clamp(model.PortraitWidth, 40, 400);
            entity.PortraitHeight = Math.Clamp(model.PortraitHeight, 40, 500);
            if (ClsSecurity.IsSafeUrl(model.OgImagePath)) entity.OgImagePath = model.OgImagePath.Trim();
            entity.OgImageAltText = model.OgImageAltText?.Trim() ?? string.Empty;
            if (ClsSecurity.IsSafeUrl(model.FaviconIcoPath)) entity.FaviconIcoPath = model.FaviconIcoPath.Trim();
            if (ClsSecurity.IsSafeUrl(model.FaviconSvgPath)) entity.FaviconSvgPath = model.FaviconSvgPath.Trim();
            if (ClsSecurity.IsSafeUrl(model.AppleTouchIconPath)) entity.AppleTouchIconPath = model.AppleTouchIconPath.Trim();

            entity.ServicesKicker = model.ServicesKicker?.Trim() ?? string.Empty;
            entity.ServicesTitle = model.ServicesTitle?.Trim() ?? string.Empty;
            entity.ServicesSubtitle = model.ServicesSubtitle?.Trim() ?? string.Empty;
            entity.PediatricNoticeTitle = model.PediatricNoticeTitle?.Trim() ?? string.Empty;
            entity.PediatricNoticeText = model.PediatricNoticeText?.Trim() ?? string.Empty;
            entity.ShowPediatricNotice = model.ShowPediatricNotice;

            entity.GuidanceKicker = model.GuidanceKicker?.Trim() ?? string.Empty;
            entity.GuidanceTitle = model.GuidanceTitle?.Trim() ?? string.Empty;
            entity.GuidanceSubtitle = model.GuidanceSubtitle?.Trim() ?? string.Empty;
            entity.SymptomsCardTitle = model.SymptomsCardTitle?.Trim() ?? string.Empty;
            entity.SymptomsCardDescription = model.SymptomsCardDescription?.Trim() ?? string.Empty;
            entity.TipsCardTitle = model.TipsCardTitle?.Trim() ?? string.Empty;
            entity.TipsCardDescription = model.TipsCardDescription?.Trim() ?? string.Empty;

            entity.BookingKicker = model.BookingKicker?.Trim() ?? string.Empty;
            entity.BookingTitle = model.BookingTitle?.Trim() ?? string.Empty;
            entity.BookingSubtitle = model.BookingSubtitle?.Trim() ?? string.Empty;
            entity.ScheduleCardTitle = model.ScheduleCardTitle?.Trim() ?? string.Empty;
            entity.ScheduleCardSubtitle = model.ScheduleCardSubtitle?.Trim() ?? string.Empty;
            entity.ScheduleCallLabel = model.ScheduleCallLabel?.Trim() ?? string.Empty;
            entity.BookingCardTitle = model.BookingCardTitle?.Trim() ?? string.Empty;
            entity.BookingCardSubtitle = model.BookingCardSubtitle?.Trim() ?? string.Empty;
            entity.BookingCardPlatformLabel = model.BookingCardPlatformLabel?.Trim() ?? string.Empty;
            entity.BookingCardBadgeText = model.BookingCardBadgeText?.Trim() ?? string.Empty;
            entity.BookingCardNoticeText = model.BookingCardNoticeText?.Trim() ?? string.Empty;
            entity.BookingCardPrimaryBtnText = model.BookingCardPrimaryBtnText?.Trim() ?? string.Empty;
            entity.BookingCardSecondaryBtnText = model.BookingCardSecondaryBtnText?.Trim() ?? string.Empty;

            entity.FaqKicker = model.FaqKicker?.Trim() ?? string.Empty;
            entity.FaqTitle = model.FaqTitle?.Trim() ?? string.Empty;

            entity.ContactKicker = model.ContactKicker?.Trim() ?? string.Empty;
            entity.ContactTitle = model.ContactTitle?.Trim() ?? string.Empty;
            entity.ContactSubtitle = model.ContactSubtitle?.Trim() ?? string.Empty;
            entity.MapEmbedUrl = model.MapEmbedUrl?.Trim() ?? string.Empty;
            entity.MapEmbedTitle = model.MapEmbedTitle?.Trim() ?? string.Empty;
            entity.MapExternalUrl = model.MapExternalUrl.Trim();
            entity.MapButtonText = model.MapButtonText?.Trim() ?? string.Empty;
            entity.MapSecondaryButtonText = model.MapSecondaryButtonText?.Trim() ?? string.Empty;

            entity.FooterBrandTitle = model.FooterBrandTitle?.Trim() ?? string.Empty;
            entity.FooterSubtitlePrefix = model.FooterSubtitlePrefix?.Trim() ?? string.Empty;
            entity.ShowSeoPagesInFooter = model.ShowSeoPagesInFooter;
            entity.MobileStickyBookText = model.MobileStickyBookText?.Trim() ?? string.Empty;
            entity.MobileStickyCallText = model.MobileStickyCallText?.Trim() ?? string.Empty;

            entity.ShowServicesSection = model.ShowServicesSection;
            entity.ShowGuidanceSection = model.ShowGuidanceSection;
            entity.ShowBookingSection = model.ShowBookingSection;
            entity.ShowFaqSection = model.ShowFaqSection;
            entity.ShowContactSection = model.ShowContactSection;

            entity.UpdatedDate = DateTime.UtcNow;
            entity.UpdatedByUserId = _clsUser.GetUserId(_httpContextAccessor);

            try
            {
                await _context.SaveChangesAsync();
                _siteCache.InvalidateAll();
                await _auditLog.LogAsync(AuditActionType.Update, nameof(Table_SiteSetting), entity.SiteSettingID.ToString(), "به‌روزرسانی تنظیمات و متون صفحه اصلی سایت");
                return SaveChangesResult.Result.Save;
            }
            catch (DbUpdateException)
            {
                return SaveChangesResult.Result.UpdateException;
            }
            catch
            {
                return SaveChangesResult.Result.Exception;
            }
        }
    }
}
