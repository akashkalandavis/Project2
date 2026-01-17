using AI_Workforce_HR_Assistant.Repositories.ProjectJobDescriptionRepository;
using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;
using System.Net;
using System.Text;

namespace AI_Workforce_HR_Assistant.Services
{
    public class JobDescriptionDownloadService
    {
        private readonly IProjectJobDescriptionRepository _repository;
        private readonly ILogger<JobDescriptionDownloadService> _logger;

        public JobDescriptionDownloadService(IProjectJobDescriptionRepository jobDescriptionRepository, ILogger<JobDescriptionDownloadService> logger)
        {
            _repository = jobDescriptionRepository;
            _logger = logger;
        }

        public async Task<IActionResult> DownloadJobDescriptionAsync(string projectId, string jobProfileId)
        {
            try
            {
                var item = await _repository.GetProjectJobDescriptionSummarryAsync(projectId, jobProfileId);
                string jobDescription = item.Description;
                if (string.IsNullOrEmpty(jobDescription))
                    return new NotFoundResult();

                string uniqueFileName = Guid.Parse(item.Id).ToString("N");

                return new FileContentResult(Encoding.UTF8.GetBytes(jobDescription), "text/html")
                {
                    FileDownloadName = $"JD_{uniqueFileName}.html"
                };
            }
            catch (Exception error)
            {
                _logger.LogError($"Failed to fetch job description summary id {jobProfileId} for project {projectId}", error.Message);
                return  new StatusCodeResult((int)HttpStatusCode.InternalServerError); ;
            }
        }

        public async Task<IActionResult> DownloadSkillsAsync(string projectId, string jobProfileId)
        {
            try
            {
                var item = await _repository.GetProjectJobDescriptionSkillsAsync(projectId, jobProfileId);
                string skills = item.Skills;
                if (string.IsNullOrEmpty(skills))
                    return new NotFoundResult();

                string uniqueFileName = Guid.Parse(jobProfileId).ToString("N");

                return new FileContentResult(Encoding.UTF8.GetBytes(skills), "text/csv")
                {
                    FileDownloadName = $"JD_skills_{uniqueFileName}.csv"
                };
            }
            catch (Exception error)
            {
                _logger.LogError($"Failed to fetch job skills for job profile id {jobProfileId} for project {projectId}", error.Message);
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError); ;
            }
        }

        public async Task<IActionResult> DownloadTasksAsync(string projectId, string jobProfileId)
        {
            try
            {
                var item = await _repository.GetProjectJobDescriptionTasksAsync(projectId, jobProfileId);
                string tasks = item.Tasks;
                if (string.IsNullOrEmpty(tasks))
                    return new NotFoundResult();

                string uniqueFileName = Guid.Parse(jobProfileId).ToString("N");

                return new FileContentResult(Encoding.UTF8.GetBytes(tasks), "text/csv")
                {
                    FileDownloadName = $"JD_tasks_{uniqueFileName}.csv"
                };
            }
            catch (Exception error)
            {
                _logger.LogError($"Failed to fetch job skills for job profile id {jobProfileId} for project {projectId}", error.Message);
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError); ;
            }
        }

        public async Task<IActionResult> DownloadImapactAssementAsync(string projectId, string jobProfileId)
        {
            try
            {
                var item = await _repository.GetProjectJobDescriptionImpactAssesmentAsync(projectId, jobProfileId);
                string assessmen = item.ImpactAssessment;
                if (string.IsNullOrEmpty(assessmen))
                    return new NotFoundResult();

                string uniqueFileName = Guid.Parse(jobProfileId).ToString("N");

                return new FileContentResult(Encoding.UTF8.GetBytes(assessmen), "text/csv")
                {
                    FileDownloadName = $"JD_assessment_{uniqueFileName}.csv"
                };
            }
            catch (Exception error)
            {
                _logger.LogError($"Failed to fetch impact assessment for job profile id {jobProfileId} for project {projectId}", error.Message);
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError); ;
            }
        }

        public async Task<IActionResult> DownloadAllJobDescriptionsAsZipAsync(string projectId, string batchId)
        {
            try
            {
                var jobProfiles = await _repository.GetProjectAllJobProfilesByBatchIdAsync(projectId, batchId);
                if (jobProfiles == null || !jobProfiles.Any())
                    return new NotFoundResult();

                string tempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(tempDirectory);

                foreach (var profile in jobProfiles)
                {
                    string profileFolder = Path.Combine(tempDirectory, profile.Id);
                    Directory.CreateDirectory(profileFolder);

                    await WriteFileAsync(profileFolder, $"description_{profile.Id}.html", profile.Description, "text/html");
                    await WriteFileAsync(profileFolder, $"skills_{profile.Id}.csv", profile.Skills, "text/csv");
                    await WriteFileAsync(profileFolder, $"tasks_{profile.Id}.csv", profile.Tasks, "text/csv");
                    await WriteFileAsync(profileFolder, $"impactAssessment_{profile.Id}.csv", profile.ImpactAssessment, "text/csv");
                }

                string zipPath = Path.Combine(Path.GetTempPath(), $"JobProfiles_{Guid.NewGuid():N}.zip");
                ZipFile.CreateFromDirectory(tempDirectory, zipPath);

                var zipBytes = await File.ReadAllBytesAsync(zipPath);

                Directory.Delete(tempDirectory, true);
                File.Delete(zipPath);

                string uniqueFolderName = Guid.Parse(batchId).ToString("N");

                return new FileContentResult(zipBytes, "application/zip")
                {
                    FileDownloadName = $"Job_Profiles_{uniqueFolderName}.zip"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to download job descriptions for project {projectId} and batch {batchId}", ex);
                return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
            }
        }

        private async Task WriteFileAsync(string folderPath, string fileName, string content, string mimeType)
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                string filePath = Path.Combine(folderPath, fileName);
                await File.WriteAllTextAsync(filePath, content);
            }
        }

    }
}