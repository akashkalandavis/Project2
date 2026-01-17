using Azure.Storage.Blobs;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AI_Workforce_HR_Assistant.Services
{
    public class BlobStorageService
    {
        private readonly KeyVaultService _keyVaultService;
        private readonly ILogger<BlobStorageService> _logger;

        public BlobStorageService(KeyVaultService keyVaultService, ILogger<BlobStorageService> logger)
        {
            _keyVaultService = keyVaultService;
            _logger = logger;
        }

        public async Task UploadFileAsync(string filePath, string containerName, string projectId, DateTime uploadDate)
        {
            string connectionString = await _keyVaultService.GetSecretAsync("BlobStorageConnectionString");

            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync();

            string fileName = Path.GetFileName(filePath);
            string blobPath = $"csv-uploads/{projectId}/{uploadDate:yyyy-MM-dd}/{fileName}";

            BlobClient blobClient = containerClient.GetBlobClient(blobPath);

            using FileStream fileStream = File.OpenRead(filePath);
            await blobClient.UploadAsync(fileStream, overwrite: true);
            fileStream.Close();

            _logger.LogInformation($"Uploaded to Blob Storage: {blobPath}");
        }
    }
}
