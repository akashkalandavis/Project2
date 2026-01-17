using AI_Workforce_HR_Assistant.Models.DocumentModels;

namespace AI_Workforce_HR_Assistant.Models.RequestModels
{
    public class AddProjectMembersRequest
    {
        public required string ProjectId { get; set; }
        public required List<ProjectMemberInfo> Users { get; set; }
    }
}
