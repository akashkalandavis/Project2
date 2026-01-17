using AI_Workforce_HR_Assistant.Models.ServiceModels;
using System.Text.Json.Serialization;

namespace AI_Workforce_HR_Assistant.Models.DocumentModels
{
    public class Job
    {
        public string? Title { get; set; }
        public string? Department { get; set; }
    }

    public class NewJobDescription
    {
        public required string JobDescription { get; set; }
        public required object JobProfile { get; set; }
        public string? BatchId { get; set; }
        public string? Department { get; set; }     
        public string? Skills { get; set; }
        public string? Tasks { get; set; }
        public string? Assessment { get; set; }
        public string? Grade { get; set; }
        public string? Title { get; set; }
        public string? Team { get; set; }
    }


    public class JobDescriptionInference
    {
        public required string JobDescriptionId { get; set; }
        public required string Content { get; set; }
    }

    public class CompleteJobDescription
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [JsonPropertyName("batchId")]
        public required string BatchId { get; set; }

        [JsonPropertyName("title")]
        public required string Title { get; set; }

        [JsonPropertyName("grade")]
        public required string Grade { get; set; }

        [JsonPropertyName("team")]
        public required string Team { get; set; }

        [JsonPropertyName("department")]
        public required string Department { get; set; }

        [JsonPropertyName("profile")]
        public required IEnumerable<JobAttributes> Profile { get; set; }

        [JsonPropertyName("projectId")]
        public required string ProjectId { get; set; }

        [JsonPropertyName("skills")]
        public string? Skills { get; set; }

        [JsonPropertyName("tasks")]
        public string? Tasks { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("impactAssessment")]
        public string? ImpactAssessment { get; set; }
    }

    public class JobDescriptionProfile
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [JsonPropertyName("projectId")]
        public required string ProjectId { get; set; }
        [JsonPropertyName("profile")]
        public required IEnumerable<JobAttributes> Profile { get; set; }
    }

    public class JobDescriptionSummary
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }

        [JsonPropertyName("title")]
        public required string Title { get; set; }

        [JsonPropertyName("grade")]
        public required string Grade { get; set; }

        [JsonPropertyName("team")]
        public required string Team { get; set; }

        [JsonPropertyName("department")]
        public required string Department { get; set; }

        [JsonPropertyName("profile")]
        public required IEnumerable<JobAttributes> Profile { get; set; }

        [JsonPropertyName("projectId")]
        public required string ProjectId { get; set; }

        [JsonPropertyName("batchNumber")]
        public required string batchId { get; set; }

        [JsonPropertyName("description")]
        public required string Description { get; set; }
    }

    public class JobDescriptionSkills
    {
        [JsonPropertyName("id")]
        public required string JobDescrptionId { get; set; }

        [JsonPropertyName("profile")]
        public required IEnumerable<JobAttributes> Profile { get; set; }

        [JsonPropertyName("skills")]
        public required string Skills { get; set; }

    }

    public class JobDescriptionTasks
    {
        [JsonPropertyName("id")]
        public required string JobDescrptionId { get; set; }

        [JsonPropertyName("profile")]
        public required IEnumerable<JobAttributes> Profile { get; set; }

        [JsonPropertyName("tasks")]
        public required string Tasks { get; set; }
    }

    public class JobDescriptionImpactAssessment
    {
        [JsonPropertyName("id")]
        public required string JobDescrptionId { get; set; }

        [JsonPropertyName("profile")]
        public required IEnumerable<JobAttributes> Profile { get; set; }

        [JsonPropertyName("impactAssessment")]
        public required string ImpactAssessment { get; set; }
    }
}