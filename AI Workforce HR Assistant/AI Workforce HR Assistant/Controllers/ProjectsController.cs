using AI_Workforce_HR_Assistant.Models.DocumentModels;
using AI_Workforce_HR_Assistant.Repositories.ProjectsRepository;
using AI_Workforce_HR_Assistant.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace AI_Workforce_HR_Assistant.Controllers
{
    [ApiController]
    [Route("projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectRepository _projectsService;
        private readonly ILogger<ProjectsController> _logger;

        public ProjectsController(IProjectRepository projectsService, ILogger<ProjectsController> logger)
        {
            _projectsService = projectsService;
            _logger = logger;
        }

        [HttpPost]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateProject([FromBody] NewProject metadata)
        {
            try
            {
                await _projectsService.CreateProjectAsync(metadata);
                return Created();
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in CreateProject: {ex.Message}");
                return StatusCode(500, new { error = "Internal server error during project creation." });
            }
        }

        [HttpGet]
        [ProducesResponseType<IActionResult>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<List<ProjectDetails>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllProjects(string? search)
        {
            try
            {
                var result =  await _projectsService.GetAllProjectsAsync(search);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching projects metadata : {ex.Message}");
                return StatusCode(500, new { error = "Failed to retrieve project metadata." });
            }
        }

        [HttpGet("{projectId}")]
        [ProducesResponseType<IActionResult>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<List<ProjectDetails>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSingleProject(string projectId)
        {
            try
            {
                var result = await _projectsService.GetProjectByIdAsync(projectId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching projects metadata : {ex.Message}");
                return StatusCode(500, new { error = "Failed to retrieve project metadata." });
            }
        }

        [HttpGet("user-projects/{userId}")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUserProjects(string search, string userId)
        {
            try
            {
                if (userId == string.Empty) { return BadRequest("Invallid User Id"); }
                //TODO : Call to projects service
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching projects metadata for user {userId}: {ex.Message}");
                return StatusCode(500, new { error = "Failed to retrieve project data." });
            }
        }


        [HttpPut]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<string>(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateProject([FromBody] ProjectDetails projectDetails, string userId)
        {
            try
            {
                var result = await _projectsService.UpdateProjectAsync(projectDetails);
                return Ok(result);
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in UpdaeteProject: {ex.Message}");
                return StatusCode(500, new { error = $"Internal server error while updating project : {projectDetails.Id}." });
            }
        }

        [HttpDelete]
        [ProducesResponseType<string>(StatusCodes.Status200OK)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteProject(string projectId)
        {
            try
            {
                var isValid = Guid.TryParse(projectId, out _);
                if (!isValid) { return BadRequest("Invallid project Id"); }
                //TODO : Call to projects service
                var deletedItemId = await _projectsService.DeleteProjectAsync(projectId);
                return Ok(deletedItemId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while deleting project: {ex.Message}");
                return StatusCode(500, new { error = "Failed to delete project." });
            }
        }
    }
}