using DrShabanpourClinic.Repository.Interface.AuditLog;
using DrShabanpourClinic.Repository.Interface.FaqItem;
using DrShabanpourClinic.Repository.Interface.GuidanceItem;
using DrShabanpourClinic.Repository.Interface.MediaFile;
using DrShabanpourClinic.Repository.Interface.NavItem;
using DrShabanpourClinic.Repository.Interface.PublicSite;
using DrShabanpourClinic.Repository.Interface.SeoPage;
using DrShabanpourClinic.Repository.Interface.SeoSetting;
using DrShabanpourClinic.Repository.Interface.ServiceItem;
using DrShabanpourClinic.Repository.Interface.SiteCache;
using DrShabanpourClinic.Repository.Interface.SiteSetting;
using DrShabanpourClinic.Repository.Interface.WorkingDay;
using DrShabanpourClinic.Repository.Service.AuditLog;
using DrShabanpourClinic.Repository.Service.FaqItem;
using DrShabanpourClinic.Repository.Service.GuidanceItem;
using DrShabanpourClinic.Repository.Service.MediaFile;
using DrShabanpourClinic.Repository.Service.NavItem;
using DrShabanpourClinic.Repository.Service.PublicSite;
using DrShabanpourClinic.Repository.Service.SeoPage;
using DrShabanpourClinic.Repository.Service.SeoSetting;
using DrShabanpourClinic.Repository.Service.ServiceItem;
using DrShabanpourClinic.Repository.Service.SiteCache;
using DrShabanpourClinic.Repository.Service.SiteSetting;
using DrShabanpourClinic.Repository.Service.WorkingDay;

namespace DrShabanpourClinic.Repository
{
    public static class DependencyContainer
    {
        public static void RegisterServices(IServiceCollection services)
        {
            services.AddSingleton<ISiteCache, RepSiteCache>();
            services.AddScoped<IAuditLog, RepAuditLog>();
            services.AddScoped<IPublicSite, RepPublicSite>();
            services.AddScoped<ISiteSetting, RepSiteSetting>();
            services.AddScoped<ISeoSetting, RepSeoSetting>();
            services.AddScoped<IServiceItem, RepServiceItem>();
            services.AddScoped<IGuidanceItem, RepGuidanceItem>();
            services.AddScoped<IWorkingDay, RepWorkingDay>();
            services.AddScoped<IFaqItem, RepFaqItem>();
            services.AddScoped<INavItem, RepNavItem>();
            services.AddScoped<ISeoPage, RepSeoPage>();
            services.AddScoped<IMediaFile, RepMediaFile>();
        }
    }
}
