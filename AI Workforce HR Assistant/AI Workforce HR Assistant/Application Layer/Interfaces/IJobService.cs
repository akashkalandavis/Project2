using AI_Workforce_HR_Assistant.Models.DocumentModels;

namespace AI_Workforce_HR_Assistant.Application_Layer.Interfaces
{
    public interface IJobService
    {
        Task<List<Job>> ProcessJobFileAsync(IFormFile file);
    }
}
