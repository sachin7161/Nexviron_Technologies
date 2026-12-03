
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexviron.Application.DTOs;
using Nexviron.Application.Interfaces;
using Nexviron.Application.TeamMembers.DTOs;

namespace Nexviron.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamMembersController : ControllerBase
{
    private readonly ITeamMemberService _service;
    private readonly ILogger<TeamMembersController> _logger;

    public TeamMembersController(
        ITeamMemberService service,
        ILogger<TeamMembersController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // GET: api/TeamMembers
    // Public: active team members only.
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();

        return Ok(new ApiResponse<List<TeamMemberResponseDto>>
        {
            Success = true,
            Message = "Team members fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // GET: api/TeamMembers/admin/all
    [HttpGet("admin/all")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> GetAllForAdmin()
    {
        var result = await _service.GetAllAsync(adminView: true);

        return Ok(new ApiResponse<List<TeamMemberResponseDto>>
        {
            Success = true,
            Message = "All team members fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // GET: api/TeamMembers/1
    [HttpGet("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Team member not found.",
                Data = null,
                Errors = ["Team member not found."]
            });
        }

        return Ok(new ApiResponse<TeamMemberResponseDto>
        {
            Success = true,
            Message = "Team member fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // POST: api/TeamMembers
    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create(
        [FromForm] TeamMemberCreateDto dto)
    {
        var result = await _service.CreateAsync(dto);

        _logger.LogInformation(
            "Team member created. ID: {TeamMemberId}",
            result.TeamMemberId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.TeamMemberId },
            new ApiResponse<TeamMemberResponseDto>
            {
                Success = true,
                Message = "Team member created successfully.",
                Data = result,
                Errors = []
            });
    }

    // PUT: api/TeamMembers/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(
        int id,
        [FromForm] TeamMemberUpdateDto dto)
    {
        if (id != dto.TeamMemberId)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "TeamMemberId does not match.",
                Data = null,
                Errors = ["Route ID and TeamMemberId must match."]
            });
        }

        var result = await _service.UpdateAsync(dto);

        if (!result)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Team member not found.",
                Data = null,
                Errors = ["Team member not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Team member updated successfully.",
            Data = null,
            Errors = []
        });
    }

    // DELETE: api/TeamMembers/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Team member not found.",
                Data = null,
                Errors = ["Team member not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Team member deleted successfully.",
            Data = null,
            Errors = []
        });
    }
}
