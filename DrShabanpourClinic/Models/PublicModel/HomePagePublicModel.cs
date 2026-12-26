using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Models.PublicModel
{
    public class HomePagePublicModel
    {
        public Table_SiteSetting Site { get; set; } = new();
        public Table_SeoSetting Seo { get; set; } = new();
        public List<Table_NavItem> HeaderNavItems { get; set; } = new();
        public List<Table_NavItem> MobileNavItems { get; set; } = new();
        public List<Table_NavItem> FooterNavItems { get; set; } = new();
        public List<Table_Service> Services { get; set; } = new();
        public List<Table_GuidanceItem> Symptoms { get; set; } = new();
        public List<Table_GuidanceItem> PreVisitTips { get; set; } = new();
        public List<Table_WorkingDay> WorkingDays { get; set; } = new();
        public List<Table_FaqItem> Faqs { get; set; } = new();
        public List<Table_SeoPage> FooterSeoPages { get; set; } = new();
        public string SchemaJsonLd { get; set; } = "{}";
        public string AbsoluteBaseUrl { get; set; } = "https://www.dr-shabanpour.ir/";
        public string AbsoluteOgImageUrl { get; set; } = "https://www.dr-shabanpour.ir/images/dr-fouladi.jpg";
    }

    public class SeoPagePublicModel
    {
        public Table_SiteSetting Site { get; set; } = new();
        public Table_SeoSetting Seo { get; set; } = new();
        public Table_SeoPage Page { get; set; } = new();
        public List<Table_NavItem> HeaderNavItems { get; set; } = new();
        public List<Table_NavItem> MobileNavItems { get; set; } = new();
        public List<Table_NavItem> FooterNavItems { get; set; } = new();
        public List<Table_SeoPage> RelatedPages { get; set; } = new();
        public string SchemaJsonLd { get; set; } = "{}";
        public string CanonicalUrl { get; set; } = "https://www.dr-shabanpour.ir/";
        public string AbsoluteOgImageUrl { get; set; } = "https://www.dr-shabanpour.ir/images/dr-fouladi.jpg";
    }
}
