using static MakerChecker.Models.Enums.MackerCheckerEnum;

namespace MakerChecker.Models.ModelEntities
{
    public class StatusUpdateRequest
    {
        public int FileId { get; set; }
        public FileStatus Status { get; set; }
        public string? Remark { get; set; }
    }
}
