using MakerChecker.Models.DBEntities;
using MakerChecker.Models.ModelEntities;
using static MakerChecker.Models.Enums.MackerCheckerEnum;

namespace MakerChecker.Services.Interfaces
{
    public interface IFileService
    {
        Task<int> UploadFileAsync(string userName, IFormFile csvFile);
        Task<List<FileMetaData>> GetAllFilesAsync();
        Task<FileDownloadResult?> GetFileDataForDownloadAsync(int fileId);
        Task<bool> UpdateFileStatusAsync(int fileId, FileStatus status, string? remark);

    }
}
