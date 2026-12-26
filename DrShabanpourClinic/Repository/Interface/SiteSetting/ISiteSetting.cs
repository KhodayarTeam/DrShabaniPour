using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Repository.Interface.SiteSetting
{
    public interface ISiteSetting
    {
        Task<Table_SiteSetting> GetAsync();
        Task<SaveChangesResult.Result> UpdateAsync(Table_SiteSetting model);
    }
}
