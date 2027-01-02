using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Repository.Interface.WorkingDay
{
    public interface IWorkingDay
    {
        Task<List<Table_WorkingDay>> GetAllAsync();
        Task<Table_WorkingDay?> GetByIdAsync(long id);
        Task<SaveChangesResult.Result> SaveAsync(Table_WorkingDay model);
        Task<SaveChangesResult.Result> ToggleActiveAsync(long id);
        Task<SaveChangesResult.Result> MoveOrderAsync(long id, bool moveUp);
        Task<SaveChangesResult.Result> UpdateOrdersAsync(Dictionary<long, int> orders);
        Task<SaveChangesResult.Result> DeleteAsync(long id);
    }
}
