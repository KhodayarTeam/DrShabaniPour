using DrShabanpourClinic.Models.PublicModel;

namespace DrShabanpourClinic.Repository.Interface.PublicSite
{
    public interface IPublicSite
    {
        Task<HomePagePublicModel> GetHomePageAsync();
        Task<SeoPagePublicModel?> GetSeoPageAsync(string slug);
        Task<string> GetRobotsTxtAsync();
        Task<string> GetSitemapXmlAsync();
    }
}
