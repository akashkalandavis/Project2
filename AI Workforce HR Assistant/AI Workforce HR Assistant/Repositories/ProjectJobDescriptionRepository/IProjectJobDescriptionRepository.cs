using AI_Workforce_HR_Assistant.Application_Layer.DTOs;
using AI_Workforce_HR_Assistant.Models.DocumentModels;

namespace AI_Workforce_HR_Assistant.Repositories.ProjectJobDescriptionRepository
{
    public interface IProjectJobDescriptionRepository
    {
        public Task<string> CreateJobDescriptionAsync(string projectId, NewJobDescription request);
        public Task<string> AddProjectJobDescriptionSkillsAsync(string projectId, JobDescriptionInference request);
        public Task<string> AddProjectJobDescriptionTasksAsync(string projectId, JobDescriptionInference request);
        public Task<string> AddProjectJobDescriptionImpactAssessmentAsync(string projectId, JobDescriptionInference request);
        public Task<CompleteJobDescription> GetProjectJobDescriptionAsync(string projectId, string jobDescriptionId);
        public Task<List<JobDescriptionSummary>> GetProjectJobDescriptionProfilesAsync(string projectId, string jobDescriptionId);
        public Task<JobDescriptionSummary> GetProjectJobDescriptionSummarryAsync(string projectId, string jobDescriptionId);
        public Task<JobDescriptionTasks> GetProjectJobDescriptionTasksAsync(string projectId, string jobDescriptionId);
        public Task<JobDescriptionSkills> GetProjectJobDescriptionSkillsAsync(string projectId, string jobDescriptionId);
        public Task<JobDescriptionImpactAssessment> GetProjectJobDescriptionImpactAssesmentAsync(string projectId, string jobDescriptionId);
        public Task<IEnumerable<CompleteJobDescription>> GetProjectAllJobProfilesByBatchIdAsync(string projectId, string batchId);
    }
}
