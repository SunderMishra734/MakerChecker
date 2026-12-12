using MakerChecker.Models.DBEntities;
using MakerChecker.Models.ModelEntities;
using MakerChecker.Repositories.Interfaces;
using MakerChecker.Services.Interfaces;
using System.Text;
using static MakerChecker.Models.Enums.MackerCheckerEnum;

namespace MakerChecker.Services.Services
{
    public class FileService(IFileRepository fileRepository) : IFileService
    {
        private readonly IFileRepository fileRepository = fileRepository;

        public async Task<int> UploadFileAsync(string userName, IFormFile csvFile)
        {
            if (csvFile == null || csvFile.Length == 0)
                throw new ArgumentException("Please upload a valid, non-empty CSV file.");

            // 1. Parse CSV content first so we don't save metadata if the file is malformed
            var parsedRows = new List<(string Name, int Age, string PhoneNumber)>();

            using (var stream = csvFile.OpenReadStream())
            using (var reader = new StreamReader(stream))
            {
                string? headerLine = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(headerLine))
                    throw new InvalidOperationException("CSV file is empty.");

                int lineNumber = 1;
                while (!reader.EndOfStream)
                {
                    lineNumber++;
                    var line = await reader.ReadLineAsync();
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var columns = line.Split(',');
                    if (columns.Length < 3)
                        throw new FormatException($"Line {lineNumber} does not contain all 3 required columns (Name, Age, PhoneNumber).");

                    string name = columns[0].Trim();
                    string ageText = columns[1].Trim();
                    string phone = columns[2].Trim();

                    int? age = null;
                    if (!string.IsNullOrEmpty(ageText))
                    {
                        if (int.TryParse(ageText, out int parsedAge))
                            age = parsedAge;
                        else
                            throw new FormatException($"Invalid Age '{ageText}' on line {lineNumber}.");
                    }

                    parsedRows.Add(((string Name, int Age, string PhoneNumber))(name, age, phone));
                }
            }

            if (parsedRows.Count == 0)
                throw new InvalidOperationException("CSV file contains no data rows.");

            // 2. Insert FileMetadata first to get the generated FileId
            var metadata = new FileMetaData
            {
                FileName = Path.GetFileName(csvFile.FileName),
                UserName = userName,
                UploadedDate = DateTime.Now,
                Status = FileStatus.Pending,
                Remark = string.Empty
            };

            int fileId = await fileRepository.AddFileMetaDataAsync(metadata);

            // 3. Map parsed rows with the new FileId and insert into FileData
            var fileDataEntities = parsedRows.Select(row => new FileData
            {
                FileId = fileId,
                Name = row.Name,
                Age = row.Age,
                PhoneNumber = row.PhoneNumber
            }).ToList();

            await fileRepository.AddFileDataAsync(fileDataEntities);

            return fileId;
        }

        public async Task<List<FileMetaData>> GetAllFilesAsync()
        {
            return await fileRepository.GetAllFilesAsync();
        }

        public async Task<FileDownloadResult?> GetFileDataForDownloadAsync(int fileId)
        {
            var metadata = await fileRepository.GetFileByIdAsync(fileId);
            if (metadata == null) return null;

            var records = await fileRepository.GetFileDataByFileIdAsync(fileId);

            // Build CSV content from FileData records
            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("Name,Age,PhoneNumber");

            foreach (var row in records)
            {
                string safeName = EscapeCsvField(row.Name);
                string age = row.Age.ToString() ?? string.Empty;
                string safePhone = EscapeCsvField(row.PhoneNumber);

                csvBuilder.AppendLine($"{safeName},{age},{safePhone}");
            }

            // Ensure filename ends with .csv
            string downloadName = metadata.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase)
                ? metadata.FileName
                : $"{metadata.FileName}.csv";

            return new FileDownloadResult
            {
                FileName = downloadName,
                FileBytes = Encoding.UTF8.GetBytes(csvBuilder.ToString()),
                Metadata = metadata
            };
        }

        private static string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field)) return string.Empty;
            if (field.Contains(',') || field.Contains('"') || field.Contains('\n'))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }

        public async Task<bool> UpdateFileStatusAsync(int fileId, FileStatus status, string? remark)
        {
            if (status == FileStatus.Reject && string.IsNullOrWhiteSpace(remark))
                throw new ArgumentException("A remark is required when rejecting a file.");

            return await fileRepository.UpdateFileStatusAsync(fileId, status, remark ?? string.Empty);
        }
    }
}
