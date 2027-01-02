using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Repository.Interface.SeoPage
{
    public interface ISeoPage
    {
        Task<List<Table_SeoPage>> GetAllAsync();
        Task<Table_SeoPage?> GetByIdAsync(long id);
        Task<SaveChangesResult.Result> SaveAsync(Table_SeoPage model);
        Task<SaveChangesResult.Result> TogglePublishAsync(long id);
        Task<SaveChangesResult.Result> MoveOrderAsync(long id, bool moveUp);
        Task<SaveChangesResult.Result> UpdateOrdersAsync(Dictionary<long, int> orders);
        Task<SaveChangesResult.Result> DeleteAsync(long id);
    }
}
