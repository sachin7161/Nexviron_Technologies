
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexviron.Application.DTOs;
using Nexviron.Application.Interfaces;
using Nexviron.Application.Projects.DTOs;

namespace Nexviron.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _service;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(
        IProjectService service,
        ILogger<ProjectsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // --------------------------------------------
    // GET: api/Projects
    // --------------------------------------------

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("GET all projects called.");

        var result = await _service.GetAllAsync();

        return Ok(new ApiResponse<List<ProjectResponseDto>>
        {
            Success = true,
            Message = "Projects fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // --------------------------------------------
    // GET: api/Projects/1
    // --------------------------------------------

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation(
            "GET project called for ProjectId: {ProjectId}",
            id);

        var result = await _service.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Project not found.",
                Data = null,
                Errors = ["Project not found."]
            });
        }

        return Ok(new ApiResponse<ProjectResponseDto>
        {
            Success = true,
            Message = "Project fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // --------------------------------------------
    // GET: api/Projects/slug/citizen-services
    // --------------------------------------------

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        _logger.LogInformation(
            "GET project called for slug: {Slug}",
            slug);

        var result = await _service.GetBySlugAsync(slug);

        if (result == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Project not found.",
                Data = null,
                Errors = ["Project not found."]
            });
        }

        return Ok(new ApiResponse<ProjectResponseDto>
        {
            Success = true,
            Message = "Project fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // --------------------------------------------
    // POST: api/Projects
    // --------------------------------------------

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create(
        [FromForm] ProjectCreateDto dto)
    {
        _logger.LogInformation(
            "POST project called. Title: {Title}",
            dto.Title);

        var result = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.ProjectId },
            new ApiResponse<ProjectResponseDto>
            {
                Success = true,
                Message = "Project created successfully.",
                Data = result,
                Errors = []
            });
    }

    // --------------------------------------------
    // PUT: api/Projects/1
    // --------------------------------------------

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(
        int id,
        [FromForm] ProjectUpdateDto dto)
    {
        _logger.LogInformation(
            "PUT project called for ProjectId: {ProjectId}",
            id);

        if (id != dto.ProjectId)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "ProjectId does not match.",
                Data = null,
                Errors = ["Route ID and ProjectId must match."]
            });
        }

        var result = await _service.UpdateAsync(dto);

        if (!result)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Project not found.",
                Data = null,
                Errors = ["Project not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Project updated successfully.",
            Data = null,
            Errors = []
        });
    }

    // --------------------------------------------
    // DELETE: api/Projects/1
    // --------------------------------------------

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation(
            "DELETE project called for ProjectId: {ProjectId}",
            id);

        var result = await _service.DeleteAsync(id);

        if (!result)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Project not found.",
                Data = null,
                Errors = ["Project not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Project deleted successfully.",
            Data = null,
            Errors = []
        });
    }
}
