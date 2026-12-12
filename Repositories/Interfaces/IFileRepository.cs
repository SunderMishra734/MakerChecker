using MakerChecker.Models.DBEntities;
using static MakerChecker.Models.Enums.MackerCheckerEnum;

namespace MakerChecker.Repositories.Interfaces
{
    public interface IFileRepository
    {
        Task<int> AddFileMetaDataAsync(FileMetaData fileMetadata);
        Task<int> AddFileDataAsync(List<FileData> fileData);
        Task<List<FileMetaData>> GetAllFilesAsync();
        Task<FileMetaData?> GetFileByIdAsync(int fileId);
        Task<List<FileData>> GetFileDataByFileIdAsync(int fileId);
        Task<bool> UpdateFileStatusAsync(int fileId, FileStatus status, string remark);
    }
}
