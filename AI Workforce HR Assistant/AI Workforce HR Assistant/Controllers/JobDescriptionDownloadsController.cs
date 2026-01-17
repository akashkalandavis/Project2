using AI_Workforce_HR_Assistant.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AI_Workforce_HR_Assistant.Controllers
{
    [ApiController]
    [Route("download")]
    public class JobDescriptionDownloadsController : ControllerBase
    {
        private readonly JobDescriptionDownloadService _downloadService;

        public JobDescriptionDownloadsController(JobDescriptionDownloadService downloadService)
        {
            _downloadService = downloadService;
        }

        [HttpGet("job-description")]
        public async Task<IActionResult> GetJobDescriptionProfile(string projectId, string jobProfileId)
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                return BadRequest("A valid project is required.");
            }
            return await _downloadService.DownloadJobDescriptionAsync(projectId, jobProfileId);
        }

        [HttpGet("job-skills")]
        public async Task<IActionResult> GetJobDescriptionSkills(string projectId, string jobProfileId)
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                return BadRequest("A valid project is required.");
            }
            return await _downloadService.DownloadSkillsAsync(projectId, jobProfileId);
        }

        [HttpGet("job-tasks")]
        public async Task<IActionResult> GetJobDescriptionTasks(string projectId, string jobProfileId)
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                return BadRequest("A valid project is required.");
            }
            return await _downloadService.DownloadTasksAsync(projectId, jobProfileId);
        }

        [HttpGet("impact-assessment")]
        public async Task<IActionResult> GetJobDescriptionTaskImpactAssesment(string projectId, string jobProfileId)
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                return BadRequest("A valid project is required.");
            }
            return await _downloadService.DownloadImapactAssementAsync(projectId, jobProfileId);
        }

        [HttpGet("batch")]
        public async Task<IActionResult> GetAllJobProfiles(string projectId, string batchId)
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                return BadRequest("A valid project is required.");
            }
            return await _downloadService.DownloadAllJobDescriptionsAsZipAsync(projectId, batchId); 
        }
    }
}
