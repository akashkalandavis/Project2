using AI_Workforce_HR_Assistant.Application_Layer.DTOs;
using AI_Workforce_HR_Assistant.Models.DocumentModels;
using AI_Workforce_HR_Assistant.Services;
using AI_Workforce_HR_Assistant.StartupConfiguration;
using Microsoft.Azure.Cosmos;
using Microsoft.VisualBasic.FileIO;
using static AI_Workforce_HR_Assistant.Application_Layer.Enums.Statuses;

namespace AI_Workforce_HR_Assistant.Repositories.ProjectJobDescriptionRepository
{
    public class ProjectJobDescriptionsRepository : IProjectJobDescriptionRepository
    {
        private readonly PartitionKey _partitionKey;
        private readonly CosmosDbService _cosmosDbService;
        private readonly string _partitionKeyName = "job-description";
        private readonly string _containerPartitionKeyPath = ConfigSettings.ProjectContainerPartionKey;

        public ProjectJobDescriptionsRepository(CosmosDbService cosmosDbService)
        {
            _partitionKey = new PartitionKey(_partitionKeyName);
            _cosmosDbService = cosmosDbService;
        }

        public async Task<string> CreateJobDescriptionAsync(string projectId, NewJobDescription request)
        {
            var newItem = new
            {
                id = Guid.NewGuid().ToString(),
                projectId,
                batchId = request.BatchId,
                title = request.Title,
                grade = request.Grade,
                team = request.Team,
                department = request.Department,
                profile = request.JobProfile,
                entityGroup = _partitionKeyName,
                description = request.JobDescription,
                tasks = request.Tasks,
                skills = request.Skills,
                impactAssessment = request.Assessment,
                _isDeleted = false,
                metaData = new MetadataInfo(),
            };

            var container = await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(projectId), _containerPartitionKeyPath);

            var result = await container.CreateItemAsync(newItem, _partitionKey);
            return result.Resource.id;
        }

        public async Task<string> AddProjectJobDescriptionSkillsAsync(string projectId, JobDescriptionInference request)
        {
            List<PatchOperation> patchOperations = new List<PatchOperation>()
            {
                PatchOperation.Add("/skills", request.Content),
                PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow)
            };

            var container = await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(projectId), _containerPartitionKeyPath);
            var dbResult = await container.PatchItemAsync<JobDescriptionSkills>(id:request.JobDescriptionId, partitionKey: _partitionKey, patchOperations: patchOperations);
            return dbResult.Resource.JobDescrptionId;
        }

        public async Task<string> AddProjectJobDescriptionTasksAsync(string projectId, JobDescriptionInference request)
        {
            List<PatchOperation> patchOperations = new List<PatchOperation>()
            {
                PatchOperation.Replace("/tasks", request.Content),
                PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow)
            };

            var container = await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(projectId), _containerPartitionKeyPath);
            var dbResult = await container.PatchItemAsync<JobDescriptionTasks>(request.JobDescriptionId, _partitionKey, patchOperations);
            return dbResult.Resource.JobDescrptionId;
        }

        public async Task<string> AddProjectJobDescriptionImpactAssessmentAsync(string projectId, JobDescriptionInference request)
        {
            List<PatchOperation> patchOperations = new List<PatchOperation>()
            {
                PatchOperation.Set("/impactAssesment", request.Content),
                PatchOperation.Replace("/metadata/LastUpdated", DateTime.UtcNow)
            };

            var container = await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(projectId), _containerPartitionKeyPath);
            var dbResult = await container.PatchItemAsync<JobDescriptionImpactAssessment>(request.JobDescriptionId, _partitionKey, patchOperations);
            return dbResult.Resource.JobDescrptionId;
        }

        public async Task<CompleteJobDescription> GetProjectJobDescriptionAsync(string projectId, string jobDescriptionId)
        {
            var container = await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(projectId), _containerPartitionKeyPath);

            var dbResult = await container.ReadItemAsync<CompleteJobDescription>(jobDescriptionId, _partitionKey);
            return dbResult.Resource;
        }

        public async Task<List<JobDescriptionSummary>> GetProjectJobDescriptionProfilesAsync(string projectId, string jobDescriptionId)
        {
            var container = await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(projectId), _containerPartitionKeyPath);

            var query = new QueryDefinition("SELECT * FROM c WHERE c.projectId = @projectId AND c._isDeleted = @status")
                            .WithParameter("@projectId", projectId)
                            .WithParameter("@status", false);

            var results = new List<JobDescriptionSummary>();
            using FeedIterator<JobDescriptionSummary> resultSetIterator = container.GetItemQueryIterator<JobDescriptionSummary>(query, requestOptions: new QueryRequestOptions()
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

        public async Task<JobDescriptionSummary> GetProjectJobDescriptionSummarryAsync(string projectId, string jobDescriptionId)
        {
            var container = await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(projectId), _containerPartitionKeyPath);

            var dbResult = await container.ReadItemAsync<JobDescriptionSummary>(jobDescriptionId, _partitionKey);
            return dbResult.Resource;
        }

        public async Task<JobDescriptionTasks> GetProjectJobDescriptionTasksAsync(string projectId, string jobDescriptionId)
        {
            var container = await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(projectId), _containerPartitionKeyPath);

            var dbResult = await container.ReadItemAsync<JobDescriptionTasks>(jobDescriptionId, _partitionKey);
            return dbResult.Resource;
        }

        public async Task<JobDescriptionSkills> GetProjectJobDescriptionSkillsAsync(string projectId, string jobDescriptionId)
        {
            var container = await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(projectId), _containerPartitionKeyPath);

            var dbResult = await container.ReadItemAsync<JobDescriptionSkills>(jobDescriptionId, _partitionKey);
            return dbResult.Resource;
        }

        public async Task<JobDescriptionImpactAssessment> GetProjectJobDescriptionImpactAssesmentAsync(string projectId, string jobDescriptionId)
        {
            var container = await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(projectId), _containerPartitionKeyPath);

            var dbResult = await container.ReadItemAsync<JobDescriptionImpactAssessment>(jobDescriptionId, _partitionKey);
            return dbResult.Resource;
        }

        public async Task<IEnumerable<CompleteJobDescription>>GetProjectAllJobProfilesByBatchIdAsync(string projectId, string batchId)
        {
            var container = await _cosmosDbService.GetContainerAsync(_cosmosDbService.GetProjectContainerName(projectId), _containerPartitionKeyPath);

            var query = new QueryDefinition("SELECT * FROM c WHERE c.batchId = @batchId")
                .WithParameter("@batchId", batchId);

            var results = new List<CompleteJobDescription>();

            using (FeedIterator<CompleteJobDescription> iterator = container.GetItemQueryIterator<CompleteJobDescription>(query, requestOptions: new QueryRequestOptions()
            {
                PartitionKey = _partitionKey
            }))
            {
                while (iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync();
                    results.AddRange(response);
                }
            }
            return results;
        }
    }
}
