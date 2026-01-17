using AI_Workforce_HR_Assistant.Models.DocumentModels;
using AI_Workforce_HR_Assistant.Repositories.ProjectsRepository;
using Microsoft.AspNetCore.Mvc;

namespace AI_Workforce_HR_Assistant.Services
{
    public class UsersService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly ILogger<UsersService> _logger;

        public UsersService(IProjectRepository projectRepository, ILogger<UsersService> logger)
        {
            _projectRepository = projectRepository;
            _logger = logger;
        }

        public async Task<string> LogIn()
        {
            return "user Id";
        }


        public async Task<IActionResult> UpdateProjectMembersRole(string projectId, string userId, ProjectMemberRole newRole)
        {
            var currentMembers = await _projectRepository.GetAllProjectMembersAsync(projectId);
            currentMembers.ForEach(member =>
            {
                if (member.UserId == userId)
                {
                    member.Role = newRole;
                }
            });
            return new OkObjectResult(await _projectRepository.UpdateProjectMembersAsync(currentMembers.ToArray(), projectId));
        }

        public async Task<IActionResult> AddProjectMembers(string projectId, List<ProjectMemberInfo> NnewMembers)
        {
            var currentMembers = await _projectRepository.GetAllProjectMembersAsync(projectId);
            NnewMembers.ForEach(member =>
            {
                member.Role = ProjectMemberRole.member;
                if (!currentMembers.Contains(member))
                    currentMembers.Add(member);
            });
            return new OkObjectResult(await _projectRepository.UpdateProjectMembersAsync(currentMembers.ToArray(), projectId));
        }

        public async Task<IActionResult> RemoveProjectMember(string projectId, string userId)
        {
            var currentMembers = await _projectRepository.GetAllProjectMembersAsync(projectId);
            var user = currentMembers.Find(member => member.UserId == userId);
            if (user != null)
            {
                currentMembers.Remove(user);
                return new OkObjectResult(await _projectRepository.UpdateProjectMembersAsync(currentMembers.ToArray(), projectId));
            }
            return new StatusCodeResult(400);
        }
    }
}
