using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Repository.Interface.MediaFile
{
    public interface IMediaFile
    {
        Task<List<Table_MediaFile>> GetAllAsync();
        Task<(SaveChangesResult.Result Result, string? ErrorMessage, Table_MediaFile? File)> UploadAsync(IFormFile file, MediaPurpose purpose);
        Task<SaveChangesResult.Result> AssignToPurposeAsync(long mediaFileId, MediaPurpose purpose);
        Task<SaveChangesResult.Result> DeleteAsync(long mediaFileId);
    }
}
