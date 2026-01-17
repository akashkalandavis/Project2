using AI_Workforce_HR_Assistant.Application_Layer.DTOs;
using AI_Workforce_HR_Assistant.Models.DocumentModels;
using Microsoft.Azure.Cosmos;
using AI_Workforce_HR_Assistant.StartupConfiguration;
using static AI_Workforce_HR_Assistant.Application_Layer.Enums.Statuses;
using AI_Workforce_HR_Assistant.Services;

namespace AI_Workforce_HR_Assistant.Repositories.SystemConfigurationsRepository
{
    public class JobDescriptionTemplateRepository
    {
        private readonly PartitionKey _partitionKey;
        private readonly Container _templatesContainer;
        private readonly CosmosDbService _cosmosDbService;
        private readonly ILogger<LLMEndpointRepository> _logger;
        private readonly string _partitionName = "job-description-template";
        private readonly string _containerName = ConfigSettings.LLMEndpointsContainerName;
        private readonly string _containerPartitionKeyPath = ConfigSettings.LLMEndpointsContainerPartionKey;

        public JobDescriptionTemplateRepository(ILogger<LLMEndpointRepository> logger, CosmosDbService cosmosDbService)
        {
            _logger = logger;
            _cosmosDbService = cosmosDbService;
            _partitionKey = new PartitionKey(_partitionName);
            _templatesContainer = _cosmosDbService.GetContainerAsync(_containerName, _containerPartitionKeyPath).Result;
        }

        public async Task<string> AddJobDescriptionTemplateAsync(JobDescriptionsRequest request)
        {
            
            using var reader = new StreamReader(request.File.OpenReadStream());
            string content = await reader.ReadToEndAsync();


            Guid id = Guid.NewGuid();
            string versionNumber = await CreateTemplateVersionNumber();
            var newTemplate = new
            {
                id = id.ToString(),
                version = versionNumber,
                fileName = request.ProjectId,
                templateContent = content,
                status = versionNumber == "001" ?AgentStatus.Active:AgentStatus.Inactive,
                metadata = new MetadataInfo(),
                configurationGroup = _partitionName,
            };

            var result = await _templatesContainer.CreateItemAsync(newTemplate, _partitionKey);
            return result.Resource.id;
        }

        private async Task<string> CreateTemplateVersionNumber()
        {
            var query = new QueryDefinition($"SELECT * FROM c WHERE c.configurationGroup = @itemGroup")
                    .WithParameter("@itemGroup", _partitionName);

            var results = new List<JobDescriptionTemplateId>();
            using FeedIterator<JobDescriptionTemplateId> resultSetIterator = _templatesContainer.GetItemQueryIterator<JobDescriptionTemplateId>(query);

            while (resultSetIterator.HasMoreResults)
            {
                var response = await resultSetIterator.ReadNextAsync();
                results.AddRange(response);
            }
            return $"{(results.Count + 1):D3}";
        }

        public async Task<List<JobDescriptionTemplate>> GetJobDescriptionTemplatesAsync(string search)
        {
            string searchParams = string.IsNullOrEmpty(search) ? "" : $" AND CONTAINS(c.version, @search)";
            var query = new QueryDefinition($"SELECT * FROM c WHERE c.status != @status {searchParams}")
                    .WithParameter("@status", AgentStatus.Archived)
                    .WithParameter("@search", search);

            var results = new List<JobDescriptionTemplate>();
            using FeedIterator<JobDescriptionTemplate> resultSetIterator = _templatesContainer.GetItemQueryIterator<JobDescriptionTemplate>(query,
                    requestOptions: new QueryRequestOptions()
                    {
                        PartitionKey = _partitionKey
                    });

            while (resultSetIterator.HasMoreResults)
            {
                var response = await resultSetIterator.ReadNextAsync();
                results.AddRange(response);
            }
            return results;
        }

        public async Task<JobDescriptionTemplate> GetActiveJobDescriptionTemplatesAsync()
        {
            var query = new QueryDefinition($"SELECT * FROM c WHERE c.configurationGroup = @itemGroup AND c.status = @status")
                    .WithParameter("@status", AgentStatus.Active)
                    .WithParameter("@itemGroup", _partitionName);

            var results = new List<JobDescriptionTemplate>();
            using FeedIterator<JobDescriptionTemplate> resultSetIterator = _templatesContainer.GetItemQueryIterator<JobDescriptionTemplate>(query);

            while (resultSetIterator.HasMoreResults)
            {
                var response = await resultSetIterator.ReadNextAsync();
                results.AddRange(response);
            }
            return results.FirstOrDefault();
        }

        public async Task<string> SetActiveJobDescriptionTemplateAsync(string jdTemplateFileId)
        {
            var query = new QueryDefinition("SELECT * FROM c WHERE c.configurationGroup = @itemGroup AND c.status = @status")
                            .WithParameter("@itemGroup", _partitionName)
                            .WithParameter("@status", AgentStatus.Active);

            var results = new List<JobDescriptionTemplate>();
            using FeedIterator<JobDescriptionTemplate> resultSetIterator = _templatesContainer.GetItemQueryIterator<JobDescriptionTemplate>(query);

            while (resultSetIterator.HasMoreResults)
            {
                var response = await resultSetIterator.ReadNextAsync();
                results.AddRange(response);
            }

            List<PatchOperation> activePatchOperations = new List<PatchOperation>()
            {
                PatchOperation.Replace("/status", AgentStatus.Active),
                PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow)
            };

            List<PatchOperation> inactivepatchOperations = new List<PatchOperation>()
            {
                PatchOperation.Replace("/status", AgentStatus.Inactive),
                PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow)
            };

            results.ForEach(item =>
            {
                _templatesContainer.PatchItemAsync<JobDescriptionTemplate>(item.Id, _partitionKey, inactivepatchOperations);
            });
            var dbResult = await _templatesContainer.PatchItemAsync<JobDescriptionTemplate>(jdTemplateFileId, _partitionKey, activePatchOperations);
            return dbResult.Resource.Id;
        }

        public async Task<string> DisableJobDescriptionTemplateAsync(string templateId)
        {
            List<PatchOperation> patchOperations = new List<PatchOperation>()
            {
                PatchOperation.Replace("/status", AgentStatus.Archived),
                PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow)
            };
            var dbResult = await _templatesContainer.PatchItemAsync<JobDescriptionTemplate>(templateId, _partitionKey, patchOperations);
            return dbResult.Resource.Id;
        }
    }
}
