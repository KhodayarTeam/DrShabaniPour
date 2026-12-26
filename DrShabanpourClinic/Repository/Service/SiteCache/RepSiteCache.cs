using DrShabanpourClinic.Repository.Interface.SiteCache;

namespace DrShabanpourClinic.Repository.Service.SiteCache
{
    /// <summary>
    /// Version-stamp cache invalidation for O(1) instant busting of all cached public pages, sitemap, and robots.txt.
    /// Registered as Singleton.
    /// </summary>
    public class RepSiteCache : ISiteCache
    {
        private int _version = 1;
        public int Version => Volatile.Read(ref _version);
        public void InvalidateAll() => Interlocked.Increment(ref _version);
    }
}
