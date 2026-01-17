using System.ComponentModel.DataAnnotations;

namespace AI_Workforce_HR_Assistant.Application_Layer.DTOs
{
    public class UploadJDTemplateFileRequest
    {
        [Required]
        public IFormFile? File { get; set; }

        [Required]
        public string? ProjectId { get; set; }

        [Required]
        public string? FileName { get; set; }
    }
}
