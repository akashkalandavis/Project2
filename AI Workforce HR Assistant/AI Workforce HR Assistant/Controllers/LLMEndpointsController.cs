using AI_Workforce_HR_Assistant.Models.DocumentModels;
using AI_Workforce_HR_Assistant.Repositories.SystemConfigurationsRepository;
using AI_Workforce_HR_Assistant.Repositories.ProjectsRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Mime;
using System.Threading.Tasks;

namespace AI_Workforce_HR_Assistant.Controllers
{
    [ApiController]
    [Route("llm-endpoints")]
    public class LLMEndpointsController : ControllerBase
    {
        private readonly LLMEndpointRepository _llmService;
        private readonly IProjectRepository _projectsService;
        private readonly ILogger<LLMEndpointsController> _logger;

        public LLMEndpointsController(LLMEndpointRepository llmService, IProjectRepository projectsService, ILogger<LLMEndpointsController> logger)
        {
            _projectsService = projectsService;
            _llmService = llmService;
            _logger = logger;
        }

        [HttpPost]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType<string>(StatusCodes.Status201Created)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateLLMEndpoint([FromBody] NewLLMEndpoint endpoint)
        {
            try
            {
                var results = await _llmService.CreateLLMEndpointAsync(endpoint);
                return Created(string.Empty, results);
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create LLM endpoint: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet]
        [ProducesResponseType<IActionResult>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<List<LLMEndpointDetails>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllLLMEndpointAsync(string? search)
        {
            try
            {
                return Ok(await _llmService.GetAllLLMEndpointAsync(search?? ""));
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create LLM endpoint: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType<string>(StatusCodes.Status200OK)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateLLMEndpoint([FromBody] NewLLMEndpoint endpoint)
        {
            try
            {
                return Ok(await _llmService.UpdateLLMEndpointAsync(endpoint));
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create LLM endpoint: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete]
        [ProducesResponseType<string>(StatusCodes.Status200OK)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteLLMEndpoint(string endpointId)
        {
            try
            {
                return Ok(await _llmService.DeleteLLMEndpointAsync(endpointId));
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create LLM endpoint: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("{projectId}/project-default/{endpointId}")]
        [ProducesResponseType<string>(StatusCodes.Status200OK)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SetProjecActivetLLMEndpointAsync(string projectId, string endpointId)
        {
            try
            {
                return Ok(await _projectsService.SetProjectLLMEndpointAsync(projectId, endpointId));
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to set project default LLM endpoint id - {endpointId}: {ex.Message}");
                return StatusCode(500, new { error = "Unexpected server error" });
            }
        }

        [HttpPut("system-default/{endpointId}")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType<string>(StatusCodes.Status200OK)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<IActionResult>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SetDefaultLLMEndpoint(string endpointId)
        {
            try
            {
                return Ok(await _llmService.SetDefaultLLMEndpointAsync(endpointId));
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to set default LLM endpoint id - {endpointId}: {ex.Message}");
                return StatusCode(500, new { error = "Unexpected server error" });
            }
        }
    }
}
