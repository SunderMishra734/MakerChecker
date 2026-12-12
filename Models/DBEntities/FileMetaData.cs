using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static MakerChecker.Models.Enums.MackerCheckerEnum;

namespace MakerChecker.Models.DBEntities
{
    [Table("FileMetaData")]
    public class FileMetaData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FileId { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string UserName { get; set; } = string.Empty;

        public DateTime UploadedDate { get; set; } = DateTime.Now;

        public FileStatus Status { get; set; } = FileStatus.Pending;

        [MaxLength(500)]
        public string Remark { get; set; } = string.Empty;
    }
}
