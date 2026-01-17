using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static AI_Workforce_HR_Assistant.Application_Layer.Enums.Statuses;

namespace AI_Workforce_HR_Assistant.Models.DocumentModels
{
    public class JDTemplate
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = default!;
        [JsonPropertyName("fileId")]
        public string FileId { get; set; } = default!;
        [Required]
        [JsonPropertyName("fileName")]
        public string FileName { get; set; } = default!;
        [JsonPropertyName("fileType")]
        public string FileType { get; set; } = "JDTemplate"; 
        [Required]
        [JsonPropertyName("projectId")]
        public string ProjectId { get; set; } = default!;
        [Required]
        [JsonPropertyName("jdTemplateContent")]
        public string? JDTemplateContent { get; set; } = default!;
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        [JsonPropertyName("createdBy")]
        public CreatedByInfo? CreatedBy { get; set; } = default!;
        [JsonPropertyName("metaData")]
        public MetadataInfo? Metadata { get; set; } = new();
        [Required]
        [JsonPropertyName("jdTemplateActive")]
        public bool JDTemplateActive { get; set; } = true;
    }

    public class JobDescriptionTemplateId
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }
    }

        public class JobDescriptionTemplate
    {
        [Required]
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [Required]
        [JsonPropertyName("version")]
        public required string Version { get; set; }

        [Required]
        [JsonPropertyName("templateContent")]
        public required string TemplateContent { get; set; }

        [Required]
        [JsonPropertyName("status")]
        public AgentStatus Status { get; set; }

        [Required]
        [JsonPropertyName("configurationGroup")]
        public string ConfigurationGroup { get; set; }

        [Required]
        [JsonPropertyName("metadata")]
        public MetadataInfo? Metadata { get; set; } = new();
    }
}
