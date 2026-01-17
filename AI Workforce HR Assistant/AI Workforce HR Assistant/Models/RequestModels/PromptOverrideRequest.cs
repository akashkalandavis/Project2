using System.Text.Json.Serialization;

namespace AI_Workforce_HR_Assistant.Models.RequestModels
{
    public class PromptOverrideRequest
    {
        [JsonPropertyName("systemPromt")]
        public required string SystemPromt { get; set; }

        [JsonPropertyName("userPromt")]
        public required string UserPrompt { get; set; }

        [JsonPropertyName("agentId")]
        public required string AgentId { get; set; }

        [JsonPropertyName("agentTopic")]
        public required string Topic { get; set; }
    }
}
