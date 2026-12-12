using MakerChecker.Models.DBEntities;

namespace MakerChecker.Models.ModelEntities
{
    public class FileDownloadResult
    {
        public string FileName { get; set; } = string.Empty;
        public byte[] FileBytes { get; set; } = [];
        public string ContentType { get; set; } = "text/csv";
        public FileMetaData Metadata { get; set; } = null!;
    }
}
