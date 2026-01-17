namespace AI_Workforce_HR_Assistant.Models.ServiceModels
{
    public class TableMappedCSV
    {
        public required string[] Headers { get; set; } = [];
        public required List<string[]> Rows { get; set; } = new List<string[]>();
    }
}
