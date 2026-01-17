using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AI_Workforce_HR_Assistant.Models.DocumentModels
{
    public class NewProject
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; } = default!;

        [JsonPropertyName("name")]
        public required string ProjectName { get; set; }

        [JsonPropertyName("industry")]
        public required string Industry { get; set; }

        public required string Description { get; set; }

        [JsonPropertyName("engagementCode")]
        public string? EngagementCode { get; set; }

        [JsonPropertyName("projectAdminId")]
        public string? ProjectAdminId { get; set; }

        [JsonPropertyName("projectAdmin")]
        public ProjectMemberInfo? ProjectAdmin { get; set; }
    }

    public class ProjectDetails
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [JsonPropertyName("name")]
        public required string ProjectName { get; set; }

        public required string Industry { get; set; }

        public required string Description { get; set; }

        [JsonPropertyName("engagementCode")]
        public string? EngagementCode { get; set; }

        [JsonPropertyName("members")]
        public List<ProjectMemberInfo>? ProjectMembers { get; set; }

        [JsonPropertyName("endpointId")]
        public string? EndpointId { get; set; }

        [JsonPropertyName("metadata")]
        public required MetadataInfo Metadata { get; set; }

        [JsonPropertyName("projectStatus")]
        public Status? ProjectStatus { get; set; }
    }

    public enum Status
    {
        active,
        archived,
        deleted,
        provisioning,
        unkown
    }
    
    public class AllProjectMembers
    {
        public required string Id { get; set; }
        public required List<ProjectMemberInfo> ProjectMembers { get; set; }
    }

    public class ProjectMemberInfo
    {
        [JsonPropertyName("id")]
        public required string UserId { get; set; }

        [JsonPropertyName("email")]
        public required string Email { get; set; }
        public ProjectMemberRole? Role { get; set; } = ProjectMemberRole.member;
    }

    public enum ProjectMemberRole
    {
        admin,
        member
    }

    public class CreatedByInfo
    {
        public string? UserID { get; set; } = default!;
        public string? UserRole { get; set; } = default!;
    }

    public class UserRoleInfo
    {
        public string? UserID { get; set; } = default!;
        public string? UserRole { get; set; } = default!;
    }

    public class MetadataInfo
    {
        public string SchemaVersion { get; set; } = "v1";
        [JsonPropertyName("dateCreated")]
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("lastUpdated")]
        public DateTime? LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
