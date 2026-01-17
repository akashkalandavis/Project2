using AI_Workforce_HR_Assistant.Models.DocumentModels;

namespace AI_Workforce_HR_Assistant.Repositories.ProjectsRepository
{
    public interface IProjectRepository
    {
        public Task CreateProjectAsync(NewProject metadata);
        public Task<List<ProjectDetails>> GetAllProjectsAsync(string search);
        public Task<ProjectDetails?> GetProjectByIdAsync(string projectId);
        public Task<string> UpdateProjectAsync(ProjectDetails metadata);
        public Task<string> SetProjectLLMEndpointAsync(string projectId, string endpointId);
        public Task<string?> GetProjectLLMEndpointAsync(string projectId);
        public Task<string> DeleteProjectAsync(string projectId);
        public Task<string> UpdateProjectMembersAsync(ProjectMemberInfo[] members, string projectId);
        public Task<List<ProjectMemberInfo>> GetAllProjectMembersAsync(string projectId);
    }
}
