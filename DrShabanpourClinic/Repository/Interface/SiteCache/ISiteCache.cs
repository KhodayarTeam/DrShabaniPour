namespace DrShabanpourClinic.Repository.Interface.SiteCache
{
    public interface ISiteCache
    {
        int Version { get; }
        void InvalidateAll();
    }
}
