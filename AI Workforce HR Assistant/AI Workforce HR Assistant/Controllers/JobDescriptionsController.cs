
using AI_Workforce_HR_Assistant.Application_Layer.DTOs;
using AI_Workforce_HR_Assistant.Services.JobDescriptionsService;
using AI_Workforce_HR_Assistant.Models.RequestModels;
using AI_Workforce_HR_Assistant.Repositories.ProjectJobDescriptionRepository;
using AI_Workforce_HR_Assistant.Repositories.SystemConfigurationsRepository;
using Microsoft.AspNetCore.Mvc;

namespace AI_Workforce_HR_Assistant.Controllers
{
    [ApiController]
    [Route("job-descriptions")]
    public class JobDescriptionsController : ControllerBase
    {
        private readonly ILogger<JobDescriptionsController> _logger;
        private readonly JobDescriptionsService _jobDescriptionService;
        private readonly Workflow2_AdvancedCopilotCapabilitiesAssessmentService _workflow2_AdvancedCopilotCapabilitiesAssessmentService;
        private readonly Workflow3_WorkdayCapabilitiesAssessmentService _workflow3_WorkdayCapabilitiesAssessmentService;
        private readonly JobDescriptionTemplateRepository _projectTemplates;
        private readonly JobDescriptionDetails _jobDescriptionDetailsService;
        private readonly IProjectJobDescriptionRepository _jobDescriptionRepository;

        public JobDescriptionsController(IProjectJobDescriptionRepository jobDescriptionRepository, JobDescriptionTemplateRepository projectJDTemplateRepository, JobDescriptionsService jobDescriptionService, JobDescriptionDetails jobDescriptionDetailsService, Workflow2_AdvancedCopilotCapabilitiesAssessmentService workflow2_AdvancedCopilotCapabilitiesAssessmentService, Workflow3_WorkdayCapabilitiesAssessmentService workflow3_WorkdayCapabilitiesAssessmentService, ILogger<JobDescriptionsController> logger)
        {
            _jobDescriptionDetailsService = jobDescriptionDetailsService;
            _jobDescriptionRepository = jobDescriptionRepository;
            _projectTemplates = projectJDTemplateRepository;
            _jobDescriptionService = jobDescriptionService;
            _workflow2_AdvancedCopilotCapabilitiesAssessmentService = workflow2_AdvancedCopilotCapabilitiesAssessmentService;
            _workflow3_WorkdayCapabilitiesAssessmentService = workflow3_WorkdayCapabilitiesAssessmentService;
            _logger = logger;
        }


        [HttpPost]
        public async Task<IActionResult> CreateSingleJobDescription([FromBody] JobDescriptionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ProjectId) || string.IsNullOrWhiteSpace(request.JobTitle) || string.IsNullOrWhiteSpace(request.Department))
            {
                return BadRequest("ProjectId, JobTitle, and Department are required.");
            }

            try
            {
                //await _jobDescriptionService.GenerateAsync(request.ProjectId, request.JobTitle, request.Department);
                return Ok(new { message = "Job Description generated successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate job description.");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{projectId}")]
        public async Task<IActionResult> GetJobDescriptions(string projectId, string? jobDescriptionSearch)
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                return BadRequest("A valid project is required.");
            }
            return Ok(await _jobDescriptionRepository.GetProjectJobDescriptionProfilesAsync(projectId, jobDescriptionSearch ?? ""));
        }



        [HttpGet("{projectId}/{jobDescriptionId}")]
        public async Task<IActionResult> GetDetailedJobDescriptionById(string projectId, string jobDescriptionId)
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                return BadRequest("A valid project is required.");
            }
            return Ok(await _jobDescriptionDetailsService.GetSingleDetailedJobDescriptionAsync(projectId, jobDescriptionId));
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteSingleJobDescription(string projectId, string jobDescriptionId)
        {
            if (string.IsNullOrWhiteSpace(projectId) || string.IsNullOrWhiteSpace(jobDescriptionId))
            {
                return BadRequest("Both project Id, and job description Id are required.");
            }
            return Ok(await _jobDescriptionDetailsService.DeleteSingleJobDescriptionAsync(projectId, jobDescriptionId));

        }

        [HttpPost("batch")]
        public async Task<IActionResult> CreateMultipleJobDescriptions([FromForm] JobDescriptionsRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ProjectId))
            {
                return BadRequest(new { error = "Project Id is required." });
            }
            return await _jobDescriptionService.CreateBatchJobDescriptions(request);
        }

        [HttpPost("template")]
        public async Task<IActionResult> AddJobDescriptionTemplate([FromForm] JobDescriptionsRequest request)
        {
            if (request.File == null || !request.File.FileName.EndsWith(".txt"))
            {
                return BadRequest("Invalid file type. Only .txt files are accepted.");
            }
            return Ok(await _projectTemplates.AddJobDescriptionTemplateAsync(request));
        }

        [HttpGet("templates")]
        public async Task<IActionResult> GetJobDescriptionTemplates(string? search)
        {
            return Ok(await _projectTemplates.GetJobDescriptionTemplatesAsync(search ?? ""));
        }

        [HttpPut("template/{id}/set-default")]
        public async Task<IActionResult> SetActiveJobDescriptionTemplate([FromRoute] string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest(new { error = "Template Id is required." });
            }
            return Ok(await _projectTemplates.SetActiveJobDescriptionTemplateAsync(id));
        }

        [HttpDelete("template/{id}")]
        public async Task<IActionResult> DisableJobDescriptionTemplates(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("Job description template Id is required.");
            }
            return Ok(await _projectTemplates.DisableJobDescriptionTemplateAsync(id));
        }

        [HttpPost("Workflow2_AdvancedCopilotCapabilitiesAssessment")]
        public async Task<IActionResult> Create([FromForm] JobDescriptionsRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ProjectId))
            {
                return BadRequest(new { error = "Project Id is required." });
            }
            return await _workflow2_AdvancedCopilotCapabilitiesAssessmentService.CreateBatchJobDescriptions(request);
        }

        [HttpPost("Workflow3_WorkdayCapabilitiesAssessment")]
        public async Task<IActionResult> CreateWorkflow3([FromForm] JobDescriptionsRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ProjectId))
            {
                return BadRequest(new { error = "Project Id is required." });
            }
            return await _workflow3_WorkdayCapabilitiesAssessmentService.CreateBatchJobDescriptions(request);
        }
    }
}
