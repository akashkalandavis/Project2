using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AI_Workforce_HR_Assistant.Application_Layer.DTOs
{
    public class JobDescriptionsRequest
    {
        [Required]
        [JsonPropertyName("file")]
        public required IFormFile File { get; set; }
        [Required]
        [JsonPropertyName("projectId")]
        public required string ProjectId { get; set; }
        
    }
}
