
using Microsoft.AspNetCore.Mvc;
using AI_Workforce_HR_Assistant.Repositories.AgentPromptsRepository;

namespace AI_Workforce_HR_Assistant.Controllers
{
    [ApiController]
    [Route("system-agents")]
    public class AgentsAndPromptsController : ControllerBase
    {
        private readonly AgentPromtsRepository _promptsService;
        private readonly ILogger<AgentsAndPromptsController> _logger;

        public AgentsAndPromptsController(AgentPromtsRepository configService, ILogger<AgentsAndPromptsController> logger)
        {
            _promptsService = configService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSystemAgent([FromBody] NewSystemAgent agent)
        {
            try
            {
                return Ok(await _promptsService.CreateAgentPromtsAsync(agent));
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create new agent prompts: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSytemAgentSummaries()
        {
            try
            {
                return Ok(await _promptsService.GetSystemAgentSummariesAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while fetching system agents : {ex.Message}");
                return StatusCode(500, new { error = "Failed to retrieve system agents." });
            }
        }

        [HttpPost("prompt-version/{agentId}")]
        public async Task<IActionResult> CreateSytemAgentPromptsVersion([FromBody] AgentPrompt agentPrompt, string agentId)
        {
            try
            {
                return Ok(await _promptsService.AddAgentPromtVersionAsync(agentPrompt, agentId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while adding new agent prompt version, agent id {agentId} : {ex.Message}");
                return StatusCode(500, new { error = "Failed to retrieve system prompts." });
            }
        }

        [HttpGet("{agentId}/prompts")]
        public async Task<IActionResult> GetSytemAgentPrompts(string agentId)
        {
            try
            {
                return Ok(await _promptsService.GetAgentPromtVersionsAsync(agentId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching agent prompts, agent id - {agentId} : {ex.Message}");
                return StatusCode(500, new { error = "Failed to retrieve system prompts." });
            }
        }


        [HttpPut("{agentId}/default-prompts/{versionId}")]
        public async Task<IActionResult> SetSytemAgentDefaultPrompts(string agentId, string versionId)
        {
            try
            {
                return Ok(await _promptsService.SetActiveAgentPromtVersionAsync(agentId, versionId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching agent prompts, agent id - {agentId} : {ex.Message}");
                return StatusCode(500, new { error = "Failed to retrieve system prompts." });
            }
        }


        [HttpDelete("{agentId}/prompt/{versionId}")]
        public async Task<IActionResult> DeleteSytemAgentPrompts(string agentId, string versionId)
        {
            try
            {
                return Ok(await _promptsService.DeleteActiveAgentPromtVersionAsync(agentId, versionId));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching agent prompts, agent id - {agentId} : {ex.Message}");
                return StatusCode(500, new { error = "Failed to retrieve system prompts." });
            }
        }

    }
}