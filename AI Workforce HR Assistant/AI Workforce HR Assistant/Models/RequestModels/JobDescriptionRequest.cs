namespace AI_Workforce_HR_Assistant.Models.RequestModels
{
    public class JobDescriptionRequest
    {
        public string ProjectId { get; set; } = default!;
        public string JobTitle { get; set; } = default!;
        public string Department { get; set; } = default!;
    }
}
