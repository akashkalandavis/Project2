using Microsoft.Azure.Cosmos;
using AI_Workforce_HR_Assistant.Models.DocumentModels;
using AI_Workforce_HR_Assistant.StartupConfiguration;
using Container = Microsoft.Azure.Cosmos.Container;
using static AI_Workforce_HR_Assistant.Application_Layer.Enums.Statuses;
using AI_Workforce_HR_Assistant.Services;

namespace AI_Workforce_HR_Assistant.Repositories.SystemConfigurationsRepository
{
    public class LLMEndpointRepository
    {
        private readonly Container _llmContainer;
        private readonly PartitionKey _partitionKey;
        private readonly CosmosDbService _cosmosDbService;
        private readonly ILogger<LLMEndpointRepository> _logger;
        private readonly string _documentPartitionKey = "llm-endpoint";
        private readonly string _containerName = ConfigSettings.LLMEndpointsContainerName;
        private readonly string _containerPartitionKeyPath = ConfigSettings.LLMEndpointsContainerPartionKey;

        public LLMEndpointRepository(CosmosDbService cosmosDbService, ILogger<LLMEndpointRepository> logger)
        {
            _logger = logger;
            _cosmosDbService = cosmosDbService;
            _partitionKey = new PartitionKey(_documentPartitionKey);
            _llmContainer = _cosmosDbService.GetContainerAsync(_containerName, _containerPartitionKeyPath).Result;
        }

        public async Task<string> CreateLLMEndpointAsync(NewLLMEndpoint endpoint)
        {
            try
            {
                var id = Guid.NewGuid();
                var cosmosItem = new 
                {
                    id,
                    name = endpoint.Name,
                    apiType = endpoint.ApiType,
                    keyVaultReference = new { 
                        apiKeySecretName = endpoint.ApiKeySecretName,
                        endpointSecretName = endpoint.EndpointSecretName
                    },
                    deploymentStandard = endpoint.DeploymentStandard,
                    isDeleted = false,
                    status = AgentStatus.Inactive,
                    metadata = new MetadataInfo(),
                    configurationGroup = _documentPartitionKey,
                };

                var result = await _llmContainer.CreateItemAsync(cosmosItem, _partitionKey);
                var resultEntity = result.Resource;
                return resultEntity.id.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating the new LLM endpoint : {ex.Message}");
                throw;
            }
        }

        public async Task<string> UpdateLLMEndpointAsync(NewLLMEndpoint endpoint)
        {
            try
            {
                List<PatchOperation> patchOperations = new List<PatchOperation>()
                {
                    PatchOperation.Replace("/name", endpoint.Name),
                    PatchOperation.Replace("/apiType", endpoint.ApiType),
                    PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow),
                    PatchOperation.Replace("/deploymentStandard", endpoint.DeploymentStandard),
                    PatchOperation.Replace("/keyVaultReference/apiKeySecretName", endpoint.ApiKeySecretName),
                    PatchOperation.Replace("/keyVaultReference/endpointSecretName", endpoint.EndpointSecretName)
                };

                var result = await _llmContainer.PatchItemAsync<LLMEndpointDetails>(endpoint.Id, _partitionKey, patchOperations);
                return result.Resource.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while editting LLM endpoint with id - {endpoint.Id}: {ex.Message}");
                throw;
            }
        }

        public async Task<LLMEndpointDetails> GetActiveLLMEndpointAsync(AgentStatus status, string? agentId)
        {
            var results = new List<LLMEndpointDetails>();
            try
            {
                var serachParams = string.IsNullOrEmpty(agentId) ? " c.status = @endpointStatus " : "c.status != @endpointStatus AND c.id = @agentId";
                var query = new QueryDefinition($"SELECT * FROM c WHERE {serachParams}")
                    .WithParameter("@partition", _documentPartitionKey)
                    .WithParameter("@endpointStatus", status)
                    .WithParameter("@agentId", agentId);

                using FeedIterator<LLMEndpointDetails> resultSet = _llmContainer.GetItemQueryIterator<LLMEndpointDetails>(query,
                    requestOptions: new QueryRequestOptions()
                    {
                        PartitionKey = _partitionKey
                    });

                while (resultSet.HasMoreResults)
                {
                    var response = await resultSet.ReadNextAsync();
                    results.AddRange(response);
                }
                return results.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while fetching all LLM endpoint : {ex.Message}");
                throw;
            }
        }

        public async Task<List<LLMEndpointDetails>> GetAllLLMEndpointAsync(string search)
        {
            var results = new List<LLMEndpointDetails>();
            try
            {
                var searchParams = string.IsNullOrEmpty(search) ? "" : $" AND CONTAINS(c.name, @search)";
                var query = new QueryDefinition($"SELECT * FROM c WHERE c.configurationGroup = @partition AND c.status != @endpointStatus {searchParams}")
                    .WithParameter("@endpointStatus", AgentStatus.Archived)
                    .WithParameter("@partition", _documentPartitionKey)
                    .WithParameter("@search", search);

                using FeedIterator<LLMEndpointDetails> resultSet = _llmContainer.GetItemQueryIterator<LLMEndpointDetails>(query);
                while (resultSet.HasMoreResults)
                {
                    var response = await resultSet.ReadNextAsync();
                    results.AddRange(response);
                }

                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while fetching all LLM endpoint : {ex.Message}");
                throw;
            }
        }

        public async Task<string> SetDefaultLLMEndpointAsync(string endpointId)
        {
            try
            {
                var oldDefaults = new List<LLMEndpointDetails>();

                var query = new QueryDefinition("SELECT * FROM c WHERE c.configurationGroup = @partition AND c.isDeleted = @isDeleted AND c.status = @endpointStatus")
                    .WithParameter("@endpointStatus", AgentStatus.Active)
                    .WithParameter("@partition", _documentPartitionKey)
                    .WithParameter("@isDeleted", false);

                using FeedIterator<LLMEndpointDetails> resultSet = _llmContainer.GetItemQueryIterator<LLMEndpointDetails>(query);
                while (resultSet.HasMoreResults)
                {
                    var response = await resultSet.ReadNextAsync();
                    oldDefaults.AddRange(response);
                }

                List<PatchOperation> InactivepatchOperations = new List<PatchOperation>()
                {
                    PatchOperation.Replace("/status", AgentStatus.Inactive),
                    PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow)
                };
                oldDefaults.ForEach(async item => {
                    if(item.Id != endpointId)
                        await _llmContainer.PatchItemAsync<LLMEndpointDetails>(item.Id, _partitionKey, InactivepatchOperations);
                });

                List<PatchOperation> ActivepatchOperations = new List<PatchOperation>()
                {
                    PatchOperation.Replace("/status", AgentStatus.Active),
                    PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow)
                };
                await _llmContainer.PatchItemAsync<LLMEndpointDetails>(endpointId, _partitionKey, ActivepatchOperations);
               
                return endpointId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while editting LLM endpoint with id - {endpointId}: {ex.Message}");
                throw;
            }
        }

        public async Task<string> DeleteLLMEndpointAsync(string endpointId)
        {
            try
            {
                List<PatchOperation> patchOperations = new List<PatchOperation>()
                {
                    PatchOperation.Replace("/isDeleted", true),
                    PatchOperation.Replace("/status", AgentStatus.Active),
                    PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow)
                };

                var result = await _llmContainer.PatchItemAsync<LLMEndpointDetails>(endpointId, _partitionKey, patchOperations);
                return result.Resource.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while attempting to deleting LLM endpoint with id - {endpointId}: {ex.Message}");
                throw;
            }
        }
    }
}
