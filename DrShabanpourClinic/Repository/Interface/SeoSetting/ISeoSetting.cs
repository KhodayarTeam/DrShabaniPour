using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Repository.Interface.SeoSetting
{
    public interface ISeoSetting
    {
        Task<Table_SeoSetting> GetAsync();
        Task<SaveChangesResult.Result> UpdateAsync(Table_SeoSetting model, string sameAsLines);
    }
}
