using AI_Workforce_HR_Assistant.Models.DocumentModels;

namespace AI_Workforce_HR_Assistant.Models.RequestModels
{
    public class UpdateMembersRoleRequest
    {
        public required string UserId { get; set; }
        public required string ProjectId { get; set; }
        public required ProjectMemberRole Role { get; set; }
    }
}
