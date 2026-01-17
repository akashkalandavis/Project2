namespace AI_Workforce_HR_Assistant.Models.ServiceModels
{
    public class DetailedJobDescriptionView
    {
        public TableMappedCSV? ImpactAssessment { get; set; }
        public TableMappedCSV? Skills { get; set; }
        public TableMappedCSV? Tasks { get; set; }
        public  string? Description { get; set; }
        public  string? Department { get; set; }
        public string? ProjectId { get; set; }
        public string? BatchId { get; set; }
        public string? Grade { get; set; }
        public string? Title { get; set; }
        public string? Team { get; set; }
        public string? Id { get; set; }
    }
}
