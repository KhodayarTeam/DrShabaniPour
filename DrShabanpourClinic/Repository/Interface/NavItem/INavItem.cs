using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Repository.Interface.NavItem
{
    public interface INavItem
    {
        Task<List<Table_NavItem>> GetAllAsync(int? location = null);
        Task<Table_NavItem?> GetByIdAsync(long id);
        Task<SaveChangesResult.Result> SaveAsync(Table_NavItem model);
        Task<SaveChangesResult.Result> ToggleActiveAsync(long id);
        Task<SaveChangesResult.Result> MoveOrderAsync(long id, bool moveUp);
        Task<SaveChangesResult.Result> UpdateOrdersAsync(Dictionary<long, int> orders);
        Task<SaveChangesResult.Result> DeleteAsync(long id);
    }
}
