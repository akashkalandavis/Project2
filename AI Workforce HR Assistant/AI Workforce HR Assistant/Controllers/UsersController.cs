using AI_Workforce_HR_Assistant.Models.DocumentModels;
using AI_Workforce_HR_Assistant.Models.RequestModels;
using AI_Workforce_HR_Assistant.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace AI_Workforce_HR_Assistant.Controllers
{
    [ApiController]
    [Route("users")]
    public class UsersController : ControllerBase
    {
        private readonly UsersService _usersServce;
        private readonly ILogger<UsersController> _logger;

        public UsersController(UsersService usersServce, ILogger<UsersController> logger)
        {
            _usersServce = usersServce;
            _logger = logger;
        }

        [HttpGet("login")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login()
        {
            try
            {
                return Ok(await _usersServce.LogIn());
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while Logging in user: {ex.Message}");
                return StatusCode(500, new { error = "Internal server error during user log in." });
            }
        }

        //[HttpGet()]
        //[Consumes(MediaTypeNames.Application.Json)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //public async Task<IActionResult> GetApplicationUsers()
        //{
        //    try
        //    {
        //        return await _usersServce.GetAllApplicationUsers();
        //    }
        //    catch (ArgumentException argEx)
        //    {
        //        return BadRequest(new { error = argEx.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error while getting list of application user: {ex.Message}");
        //        return StatusCode(500, new { error = "Internal server error while fetching users." });
        //    }
        //}

        [HttpPut("update-member-role")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateProjectMembersRole(UpdateMembersRoleRequest projectMember)
        {
            try
            {
                return Ok(await _usersServce.UpdateProjectMembersRole(projectMember.ProjectId, projectMember.UserId, projectMember.Role));
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while getting list of application user: {ex.Message}");
                return StatusCode(500, new { error = "Internal server error while fetching users." });
            }
        }

        [HttpPost("add-project-members")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AddProjectMembers([FromBody] AddProjectMembersRequest requestData)
        {
            try
            {
                return await _usersServce.AddProjectMembers(requestData.ProjectId, requestData.Users);
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while getting list of application user: {ex.Message}");
                return StatusCode(500, new { error = "Internal server error while fetching users." });
            }
        }

        [HttpDelete("remove-project-member")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RemoveProjectMember(string projectId, string userId)
        {
            try
            {
                return Ok(await _usersServce.RemoveProjectMember(projectId, userId));
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while getting list of application user: {ex.Message}");
                return StatusCode(500, new { error = "Internal server error while fetching users." });
            }
        }
    }
}
