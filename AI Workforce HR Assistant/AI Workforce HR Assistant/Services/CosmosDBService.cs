using AI_Workforce_HR_Assistant.StartupConfiguration;
using Microsoft.Azure.Cosmos;
using Container = Microsoft.Azure.Cosmos.Container;

namespace AI_Workforce_HR_Assistant.Services
{
    public class CosmosDbService
    {
        public readonly Database _dbContext;
        private readonly CosmosClient _cosmosClient;
        private readonly ILogger<CosmosDbService> _logger;
        private readonly string _dbName = ConfigSettings.CosmosDataBaseName;

        public CosmosDbService(KeyVaultService keyVaultService, ILogger<CosmosDbService> logger)
        {
            _logger = logger;

            try
            {
                string connectionString = keyVaultService.GetSecretAsync("CosmosDbConnectionString").GetAwaiter().GetResult();
                _cosmosClient = new CosmosClient(connectionString);
                _logger.LogInformation("Cosmos DB client initialized.");
                _dbContext = _cosmosClient.CreateDatabaseIfNotExistsAsync(_dbName).Result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to initialize Cosmos DB client: {ex.Message}");
                throw;
            }
        }

        public CosmosClient Client => _cosmosClient;

        public async Task<Container> GetContainerAsync(string databaseName, string containerName, string partitionKeyPath = "/id")
        {
            Database database = await _cosmosClient.CreateDatabaseIfNotExistsAsync(databaseName);
            ContainerProperties containerProperties= new ContainerProperties(containerName, partitionKeyPath);
            Container container = await database.CreateContainerIfNotExistsAsync(containerProperties);
            _logger.LogInformation($"Container '{containerName}' in DB '{databaseName}' is ready with partition key '{partitionKeyPath}'.");
            return container;
        }

        public async Task<Container> GetContainerAsync(string containerName, string partitionPath = "/id")
        {
            ContainerProperties containerProperties = new ContainerProperties(containerName, partitionPath);
            Container container = await _dbContext.CreateContainerIfNotExistsAsync(containerProperties);
            _logger.LogInformation($"Container '{containerName}' in DB '{_dbName}' is ready with partition key '{partitionPath}'.");
            return container;
        }

        public string GetProjectContainerName(string projectId)
        {
            return $"Project-{Guid.Parse(projectId):N}";
        }
    }
}
