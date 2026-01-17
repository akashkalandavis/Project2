using AI_Workforce_HR_Assistant.Application_Layer.Interfaces;
using AI_Workforce_HR_Assistant.Models.DocumentModels;
using AI_Workforce_HR_Assistant.Repositories.FileRepository;

namespace AI_Workforce_HR_Assistant.Application_Layer.Services
{
    public class JobService : IJobService
    {
        private readonly IFileRepository _fileRepository;
        private readonly ILogger<JobService> _logger;

        public JobService(IFileRepository fileRepository, ILogger<JobService> logger)
        {
            _fileRepository = fileRepository;
            _logger = logger;
        }

        public async Task<List<Job>> ProcessJobFileAsync(IFormFile file)
        {
            var jobs = new List<Job>();
            _logger.LogInformation("Processing job file...");

            using var reader = new StreamReader(file.OpenReadStream());
            await reader.ReadLineAsync(); // Skip header

            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                if (!string.IsNullOrWhiteSpace(line))
                {
                    var values = line.Split(',');
                    if (values.Length >= 2)
                    {
                        jobs.Add(new Job { Title = values[0], Department = values[1] });
                    }
                }
            }

            return jobs;
        }
    }
}

