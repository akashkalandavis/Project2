using AI_Workforce_HR_Assistant.Models.DocumentModels;
using AI_Workforce_HR_Assistant.Models.ServiceModels;
using AI_Workforce_HR_Assistant.Services;
using AI_Workforce_HR_Assistant.StartupConfiguration;
using Microsoft.Azure.Cosmos;
using System.Collections.Generic;
using static AI_Workforce_HR_Assistant.Application_Layer.Enums.Statuses;
using Container = Microsoft.Azure.Cosmos.Container;

namespace AI_Workforce_HR_Assistant.Repositories.AgentPromptsRepository
{
    public class AgentPromtsRepository
    {

        private readonly Container _agentsContainer;
        private readonly PartitionKey _partitionKey;
        private readonly CosmosDbService _cosmosDbService;
        private readonly ILogger<AgentPromtsRepository> _logger;
        private readonly string _documentPartitionName = "agent-prompts";
        private readonly string _containerName = ConfigSettings.LLMEndpointsContainerName;
        private readonly string _containerPartitionPath = ConfigSettings.LLMEndpointsContainerPartionKey;

        public AgentPromtsRepository(CosmosDbService cosmosDbService, ILogger<AgentPromtsRepository> logger)
        {
            _logger = logger;
            _cosmosDbService = cosmosDbService;
            _partitionKey = new PartitionKey(_documentPartitionName);
            _agentsContainer = _cosmosDbService.GetContainerAsync(_containerName, _containerPartitionPath).Result;
        }

        public async Task<string> CreateAgentPromtsAsync(NewSystemAgent config)
        {
            try
            {
                var propmt = new
                {
                    version = 1,
                    status = AgentStatus.Active,
                    id = Guid.NewGuid().ToString(),
                    userRole = config.Prompts.UserRole,
                    systemRole = config.Prompts.SystemRole,
                    metadata = new MetadataInfo(),
                };

                var agent = new 
                {
                    id = Guid.NewGuid().ToString(),
                    name = config.Name,
                    type = config.Type,
                    topic = config.Topic,
                    prompts = new []{ propmt },
                    status = AgentStatus.Active,
                    metadata = new MetadataInfo(),
                    configurationGroup = _documentPartitionName
                };

                var result = await _agentsContainer.CreateItemAsync(agent, _partitionKey);
                _logger.LogInformation($"Created new system agent prompts '{config.Name}'");

                return result.Resource.id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create new agent configuration: {ex.Message}");
                throw;
            }
        }

        public async Task<List<SystemAgent>> GetSystemAgentSummariesAsync()
        {
            try
            {
                var queryDefinition = new QueryDefinition("SELECT * FROM c ");
                var iterator = _agentsContainer.GetItemQueryIterator<SystemAgent>(queryDefinition,
                    requestOptions: new QueryRequestOptions()
                    {
                        PartitionKey = _partitionKey
                    });

                var results = new List<SystemAgent>();

                while (iterator.HasMoreResults)
                {
                    var result = await iterator.ReadNextAsync();
                    results.AddRange(result.Resource);
                }
                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create new agent configuration: {ex.Message}");
                throw;
            }
        }

        public async Task<string?> AddAgentPromtVersionAsync(AgentPrompt agentVersion, string agentId)
        {
            try
            {
                var itemSearch = await _agentsContainer.ReadItemAsync<SystemAgent>(agentId, _partitionKey);
                var agent = itemSearch.Resource;


                var newPromptVersion = new AgentPrompt()
                {
                    Status = AgentStatus.Inactive,
                    Id = Guid.NewGuid().ToString(),
                    Version = (agent.Prompts.Count() + 1).ToString("D3"),
                    UserRole = agentVersion.UserRole,
                    SystemRole = agentVersion.SystemRole,
                    Metadata = new MetadataInfo(),
                };

                agent.Prompts.Add(newPromptVersion);

                List<PatchOperation> patchOperations = new List<PatchOperation>()
                {
                    PatchOperation.Add("/prompts", agent.Prompts),
                    PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow),
                };

                var dbResult = await _agentsContainer.PatchItemAsync<SystemAgent>(agentId, _partitionKey, patchOperations);

                return dbResult.Resource.Id;
            }

            catch (Exception ex)
            {
                _logger.LogError($"Failed to create new agent configuration: {ex.Message}");
                throw;
            }
        }

        public async Task<List<AgentPrompt>> GetAgentPromtVersionsAsync(string agentId)
        {
            try
            {
                var itemSearch = await _agentsContainer.ReadItemAsync<SystemAgent>(agentId, _partitionKey);
                List<AgentPrompt> agentPrompts = [.. itemSearch.Resource.Prompts];

                return agentPrompts;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create new agent configuration: {ex.Message}");
                throw;
            }
        }

        public async Task<ActiveAgentsPromts> GetActiveAgentPromtVersionsAsync()
        {
            try
            {
                var queryDefinition = new QueryDefinition("SELECT * FROM c ");
                var iterator = _agentsContainer.GetItemQueryIterator<SystemAgent>(queryDefinition,
                    requestOptions: new QueryRequestOptions()
                    {
                        PartitionKey = _partitionKey
                    });

                var results = new List<SystemAgent>();
                var AllActiveAgentsPrompt = new ActiveAgentsPromts();

                while (iterator.HasMoreResults)
                {
                    var result = await iterator.ReadNextAsync();
                    results.AddRange(result.Resource);
                }

                results.ForEach(agent => {
                    var activepromts = agent.Prompts.FirstOrDefault(p => p.Status == AgentStatus.Active);
                    if (agent.Type == AgentType.Agent1)
                        AllActiveAgentsPrompt.Agent_1 = activepromts;
                    else if (agent.Type == AgentType.Agent2)
                        AllActiveAgentsPrompt.Agent_2 = activepromts;
                    else if (agent.Type == AgentType.Agent3)
                        AllActiveAgentsPrompt.Agent_3 = activepromts;
                    else if (agent.Type == AgentType.Agent4)
                        AllActiveAgentsPrompt.Agent_4 = activepromts;
                    else if (agent.Type == AgentType.Agent5)
                        AllActiveAgentsPrompt.Agent_5 = activepromts;
                    else if (agent.Type == AgentType.Agent6)
                        AllActiveAgentsPrompt.Agent_6 = activepromts;
                    else
                        AllActiveAgentsPrompt.Agent_7 = activepromts;


                });

                return AllActiveAgentsPrompt;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create new agent configuration: {ex.Message}");
                throw;
            }
        }

        public async Task<string> SetActiveAgentPromtVersionAsync(string agentId, string versionId)
        {
            try
            {
                var itemSearch = await _agentsContainer.ReadItemAsync<SystemAgent>(agentId, _partitionKey);
                var agentPrompts = itemSearch.Resource.Prompts;

                foreach (var item in agentPrompts)
                {
                    if (item.Id == versionId)
                    {
                        item.Status = AgentStatus.Active;
                        item.Metadata.LastUpdated = DateTime.UtcNow;
                    }
                    else if (item.Id != versionId && item.Status == AgentStatus.Active)
                    {
                        item.Status = AgentStatus.Inactive;
                        item.Metadata.LastUpdated = DateTime.UtcNow;
                    }
                }

                List<PatchOperation> patchOperations = [
                    PatchOperation.Replace("/prompts", agentPrompts),
                    PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow),
                ];

                var dbResult = await _agentsContainer.PatchItemAsync<SystemAgent>(agentId, _partitionKey, patchOperations);

                return dbResult.Resource.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create new agent configuration: {ex.Message}");
                throw;
            }
        }


        public async Task<string> DeleteActiveAgentPromtVersionAsync(string agentId, string versionId)
        {
            try
            {
                var itemSearch = await _agentsContainer.ReadItemAsync<SystemAgent>(agentId, _partitionKey);
                var agentPrompts = itemSearch.Resource.Prompts;

                foreach (var item in agentPrompts)
                {
                    if (item.Id == versionId)
                    {
                        item.Status = AgentStatus.Archived;
                        item.Metadata.LastUpdated = DateTime.UtcNow;
                    }
                }

                List<PatchOperation> patchOperations = [
                    PatchOperation.Replace("/prompts", agentPrompts),
                    PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow),
                ];

                var dbResult = await _agentsContainer.PatchItemAsync<SystemAgent>(agentId, _partitionKey, patchOperations);

                return dbResult.Resource.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create new agent configuration: {ex.Message}");
                throw;
            }
        }
    }
}
