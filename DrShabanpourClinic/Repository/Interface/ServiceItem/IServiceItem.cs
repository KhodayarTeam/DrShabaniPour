using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Repository.Interface.ServiceItem
{
    public interface IServiceItem
    {
        Task<List<Table_Service>> GetAllAsync();
        Task<Table_Service?> GetByIdAsync(long id);
        Task<SaveChangesResult.Result> SaveAsync(Table_Service model);
        Task<SaveChangesResult.Result> ToggleActiveAsync(long id);
        Task<SaveChangesResult.Result> MoveOrderAsync(long id, bool moveUp);
        Task<SaveChangesResult.Result> UpdateOrdersAsync(Dictionary<long, int> orders);
        Task<SaveChangesResult.Result> DeleteAsync(long id);
    }
}
