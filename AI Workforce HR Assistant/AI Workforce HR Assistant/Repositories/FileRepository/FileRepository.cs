using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AI_Workforce_HR_Assistant.Repositories.FileRepository
{
    public class FileRepository : IFileRepository
    {
        private readonly string _tempFolderPath = Path.Combine(Path.GetTempPath(), "UploadedFiles");
        private readonly ILogger<FileRepository> _logger;

        public FileRepository(ILogger<FileRepository> logger)
        {
            _logger = logger;
            Directory.CreateDirectory(_tempFolderPath); // Ensure temp folder exists
        }

        public async Task<string> SaveTemporaryFileAsync(IFormFile file)
        {
            string tempFilePath = Path.Combine(_tempFolderPath, $"{Guid.NewGuid()}_{file.FileName}");
            _logger.LogInformation($"Saving temporary file: {tempFilePath}");

            using var stream = new FileStream(tempFilePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return tempFilePath;
        }

        public async Task DeleteTemporaryFileAsync(string filePath)
        {
            if (File.Exists(filePath))
            {
                _logger.LogInformation($"Deleting temporary file: {filePath}");
                File.Delete(filePath);
            }
            await Task.CompletedTask;
        }
    }
}