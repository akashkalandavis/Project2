using Microsoft.Azure.Cosmos;
using AI_Workforce_HR_Assistant.Models.DocumentModels;
using AI_Workforce_HR_Assistant.StartupConfiguration;
using Container = Microsoft.Azure.Cosmos.Container;
using AI_Workforce_HR_Assistant.Services;

namespace AI_Workforce_HR_Assistant.Repositories.ProjectsRepository
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly Container _projectsContainer;
        private readonly CosmosDbService _cosmosDbService;
        private readonly ILogger<ProjectRepository> _logger;
        private readonly string _ContainerName = ConfigSettings.ProjectsContainerName;
        private readonly string _partitionKeyPath = ConfigSettings.ProjectsContainerPartionKey;

        public ProjectRepository(CosmosDbService cosmosDbService, ILogger<ProjectRepository> logger)
        {
            _logger = logger;
            _cosmosDbService = cosmosDbService;
            _projectsContainer = _cosmosDbService.GetContainerAsync(_ContainerName, _partitionKeyPath).Result;
        }

        public async Task CreateProjectAsync(NewProject metadata)
        {
            try
            {
                var metaInfo = new MetadataInfo()
                {
                    CreatedAt = DateTime.UtcNow,
                    LastUpdated = DateTime.UtcNow
                };

                var projectStatus =  Status.provisioning;
                var projectMembers = new List<ProjectMemberInfo>();

                if (metadata.ProjectAdmin != null)
                {
                    projectStatus = Status.active;
                    projectMembers.Add(metadata.ProjectAdmin);
                    metadata.ProjectAdmin.Role = ProjectMemberRole.admin;
                }

                var cosmosItem = new 
                {
                    id = Guid.NewGuid().ToString(),
                    industry = metadata.Industry,
                    projectName = metadata.ProjectName,
                    description = metadata.Description,
                    engagementCode = metadata.EngagementCode,
                    projectMembers,
                    projectStatus,
                    metadata = metaInfo
                };

                await _projectsContainer.CreateItemAsync(cosmosItem);
                //await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(cosmosItem.id), _containerPartitionKeyPath);
                _logger.LogInformation($"Project metadata saved in '{_ContainerName}' container.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating project and metadata: {ex.Message}");
                throw;
            }
        }


        public async Task<List<ProjectDetails>> GetAllProjectsAsync(string search)
        {
            try
            {
                string searchQuery = string.IsNullOrEmpty(search) ? "" : $"WHERE CONTAINS(c.projectName, @search) OR CONTAINS(c.description, @search) OR CONTAINS(c.industry, @search)";
                var query = new QueryDefinition($"SELECT * FROM c {searchQuery}")
                                .WithParameter("@search", search)
                                .WithParameter("@status", false);

                var results = new List<ProjectDetails>();
                using FeedIterator<ProjectDetails> resultSetIterator = _projectsContainer.GetItemQueryIterator<ProjectDetails>(query);

                while (resultSetIterator.HasMoreResults)
                {
                    var response = await resultSetIterator.ReadNextAsync();
                    results.AddRange(response);
                }
                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while fetching projects : {ex.Message}");
                throw;
            }
        }

        public async Task<string> UpdateProjectAsync(ProjectDetails metadata)
        {
            try
            {
                var partitionkey = new PartitionKey(metadata.Id);
                List<PatchOperation> patchOperations = new List<PatchOperation>()
                {
                    PatchOperation.Replace("/industry", metadata.Industry),
                    PatchOperation.Replace("/projectName", metadata.ProjectName),
                    PatchOperation.Replace("/description", metadata.Description),
                    PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow),
                    PatchOperation.Replace("/engagementCode", metadata.EngagementCode),
                };

                var dbResult = await _projectsContainer.PatchItemAsync<ProjectDetails>(metadata.Id, new PartitionKey(metadata.Id), patchOperations);
                return dbResult.Resource.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while editing project metadata: {ex.Message}");
                throw;
            }
        }


        public async Task<List<ProjectMemberInfo>> GetAllProjectMembersAsync(string projectId)
        {
            try
            {
                var projectSearch = await _projectsContainer.ReadItemAsync<AllProjectMembers>(projectId, new PartitionKey(projectId));
                return projectSearch.Resource.ProjectMembers;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while editing project metadata: {ex.Message}");
                throw;
            }
        }

        public async Task<string> UpdateProjectMembersAsync(ProjectMemberInfo[] members, string projectId)
        {
            try
            {
                List<PatchOperation> patchOperations = new List<PatchOperation>()
                {
                    PatchOperation.Replace("/projectMembers", members),
                };

                var dbResult = await _projectsContainer.PatchItemAsync<ProjectDetails>(projectId, new PartitionKey(projectId), patchOperations);
                return dbResult.Resource.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while editing project metadata: {ex.Message}");
                throw;
            }
        }

        public async Task<string?> GetProjectLLMEndpointAsync(string projectId)
        {
            try
            {
                var projectSearch = await _projectsContainer.ReadItemAsync<ProjectDetails>(projectId, new PartitionKey(projectId));
                return projectSearch.Resource.EndpointId;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while attempting to get project[{projectId}] default LLM endpoint - : {ex.Message}");
                return null;
            }
        }


        public async Task<ProjectDetails?> GetProjectByIdAsync(string projectId)
        {
            try
            {
                var projectSearch = await _projectsContainer.ReadItemAsync<ProjectDetails>(projectId, new PartitionKey(projectId));
                return projectSearch.Resource;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while attempting to get project[{projectId}] - : {ex.Message}");
                return null;
            }
        }

        public async Task<string> SetProjectLLMEndpointAsync(string projectId, string endpointId)
        {
            try
            {
                ItemResponse<ProjectDetails> response = await _projectsContainer.PatchItemAsync<ProjectDetails>(
                    id: projectId,
                    partitionKey: new PartitionKey(projectId),
                    patchOperations: [
                        PatchOperation.Set("/llmEndpointId", endpointId)
                    ]
                );

                ProjectDetails updated = response.Resource;
                return updated.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while attempting project[{projectId}] default LLM endpoint - {endpointId} : {ex.Message}");
                throw;
            }
        }

        public async Task<string> DeleteProjectAsync(string projectId)
        {
            try
            {
                var projectSearch = await _projectsContainer.ReadItemAsync<ProjectDetails>(projectId, new PartitionKey(projectId));
                var projectData = projectSearch.Resource;

                projectData.ProjectStatus = Status.deleted;
                projectData.Metadata.LastUpdated = DateTime.UtcNow;

                var deleteResult = await _projectsContainer.UpsertItemAsync(projectData);
                return deleteResult.Resource.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while soft deleting project - {projectId} : {ex.Message}");
                throw;
            }
        }
    }
}
