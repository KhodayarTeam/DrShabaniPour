using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Repository.Interface.FaqItem
{
    public interface IFaqItem
    {
        Task<List<Table_FaqItem>> GetAllAsync();
        Task<Table_FaqItem?> GetByIdAsync(long id);
        Task<SaveChangesResult.Result> SaveAsync(Table_FaqItem model);
        Task<SaveChangesResult.Result> ToggleActiveAsync(long id);
        Task<SaveChangesResult.Result> MoveOrderAsync(long id, bool moveUp);
        Task<SaveChangesResult.Result> UpdateOrdersAsync(Dictionary<long, int> orders);
        Task<SaveChangesResult.Result> DeleteAsync(long id);
    }
}
