using MakerChecker.Context;
using MakerChecker.Models.DBEntities;
using MakerChecker.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using static MakerChecker.Models.Enums.MackerCheckerEnum;

namespace MakerChecker.Repositories.Repositories
{
    public class FileRepository(MackerCheckerDbContext context) : IFileRepository
    {
        public async Task<int> AddFileMetaDataAsync(FileMetaData fileMetadata)
        {
            await context.FileMetaData.AddAsync(fileMetadata);
            await context.SaveChangesAsync();

            return fileMetadata.FileId;
        }

        public async Task<int> AddFileDataAsync(List<FileData> fileData)
        {
            await context.FileData.AddRangeAsync(fileData);
            await context.SaveChangesAsync();

            return fileData.First().FileId;
        }

        public async Task<List<FileMetaData>> GetAllFilesAsync()
        {
            return await context.FileMetaData
                .OrderByDescending(f => f.UploadedDate)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<FileMetaData?> GetFileByIdAsync(int fileId)
        {
            return await context.FileMetaData
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FileId == fileId);
        }

        public async Task<List<FileData>> GetFileDataByFileIdAsync(int fileId)
        {
            return await context.FileData
                .AsNoTracking()
                .Where(d => d.FileId == fileId)
                .ToListAsync();
        }

        public async Task<bool> UpdateFileStatusAsync(int fileId, FileStatus status, string remark)
        {
            var file = await context.FileMetaData.FindAsync(fileId);
            if (file == null) return false;

            file.Status = status;
            file.Remark = status == FileStatus.Reject ? remark : string.Empty;

            await context.SaveChangesAsync();
            return true;
        }
    }
}
