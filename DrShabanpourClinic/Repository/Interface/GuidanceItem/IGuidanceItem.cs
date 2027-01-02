using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Repository.Interface.GuidanceItem
{
    public interface IGuidanceItem
    {
        Task<List<Table_GuidanceItem>> GetAllAsync(int? groupType = null);
        Task<Table_GuidanceItem?> GetByIdAsync(long id);
        Task<SaveChangesResult.Result> SaveAsync(Table_GuidanceItem model);
        Task<SaveChangesResult.Result> ToggleActiveAsync(long id);
        Task<SaveChangesResult.Result> MoveOrderAsync(long id, bool moveUp);
        Task<SaveChangesResult.Result> UpdateOrdersAsync(Dictionary<long, int> orders);
        Task<SaveChangesResult.Result> DeleteAsync(long id);
    }
}
