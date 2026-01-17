using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static AI_Workforce_HR_Assistant.Application_Layer.Enums.Statuses;

namespace AI_Workforce_HR_Assistant.Models.DocumentModels
{
    public class NewLLMEndpoint
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; } = default!;

        [JsonPropertyName("name")]
        public required string Name { get; set; }

        [JsonPropertyName("type")]
        public string? ApiType { get; set; }

        [JsonPropertyName("deploymentStandard")]
        public required string DeploymentStandard { get; set; }
        
        [JsonPropertyName("endpointSecretName")]
        public required string EndpointSecretName { get; set; }

        [JsonPropertyName("apiKeySecretName")]
        public required string ApiKeySecretName { get; set; }
    }

    public class LLMEndpointDetails
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [JsonPropertyName("name")]
        public required string Name { get; set; }

        [JsonPropertyName("type")]
        public string? ApiType { get; set; }

        [JsonPropertyName("status")]
        public AgentStatus Status { get; set; }

        [JsonPropertyName("isDeleted")]
        public required bool IsDeleted { get; set; } = false;

        [JsonPropertyName("deploymentStandard")]
        public required string DeploymentStandard { get; set; }

        [JsonPropertyName("metadata")]
        public required MetadataInfo Metadata { get; set; }

        [JsonPropertyName("keyVaultReference")]
        public required LLMKeyVaultReference KeyVaultReference { get; set; }

        [JsonPropertyName("configurationGroup")]
        public required string ConfigurationGroup { get; set; }
    }

    public class LLMEndpointsModels
    {
        public string Id { get; set; } = default!;
        public string LLMEndpointId { get; set; } = default!;
        public string FileType { get; set; } = "LLMEndpoint";
        [Required]
        public string FileName { get; set; } = default!;
        [Required]
        public LLMKeyVaultReference KeyVaultReference { get; set; } = default!;
        public CreatedByInfo? CreatedBy {  get; set; } = default!;
        public MetadataInfo? Metadata { get; set; } = new();
    }

    public class LLMKeyVaultReference
    {
        [JsonPropertyName("endpointSecretName")]
        public string EndpointSecretName { get; set; } = default!;

        [JsonPropertyName("apiKeySecretName")]
        public string ApiKeySecretName { get; set; } = default!;
    }
}

