
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexviron.Application.DTOs;
using Nexviron.Application.Interfaces;
using Nexviron.Application.Technologies.DTOs;

namespace Nexviron.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TechnologiesController : ControllerBase
{
    private readonly ITechnologyService _service;
    private readonly ILogger<TechnologiesController> _logger;

    public TechnologiesController(
        ITechnologyService service,
        ILogger<TechnologiesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // GET: api/Technologies
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();

        return Ok(new ApiResponse<List<TechnologyResponseDto>>
        {
            Success = true,
            Message = "Technologies fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // GET: api/Technologies/1
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Technology not found.",
                Data = null,
                Errors = ["Technology not found."]
            });
        }

        return Ok(new ApiResponse<TechnologyResponseDto>
        {
            Success = true,
            Message = "Technology fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // GET: api/Technologies/slug/angular
    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var result = await _service.GetBySlugAsync(slug);

        if (result == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Technology not found.",
                Data = null,
                Errors = ["Technology not found."]
            });
        }

        return Ok(new ApiResponse<TechnologyResponseDto>
        {
            Success = true,
            Message = "Technology fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // POST: api/Technologies
    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create(
        [FromForm] TechnologyCreateDto dto)
    {
        _logger.LogInformation(
            "Creating technology: {Name}",
            dto.Name);

        var result = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.TechnologyId },
            new ApiResponse<TechnologyResponseDto>
            {
                Success = true,
                Message = "Technology created successfully.",
                Data = result,
                Errors = []
            });
    }

    // PUT: api/Technologies/1
    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(
        int id,
        [FromForm] TechnologyUpdateDto dto)
    {
        if (id != dto.TechnologyId)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "TechnologyId does not match.",
                Data = null,
                Errors = ["Route ID and TechnologyId must match."]
            });
        }

        var result = await _service.UpdateAsync(dto);

        if (!result)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Technology not found.",
                Data = null,
                Errors = ["Technology not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Technology updated successfully.",
            Data = null,
            Errors = []
        });
    }

    // DELETE: api/Technologies/1
    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Technology not found.",
                Data = null,
                Errors = ["Technology not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Technology deleted successfully.",
            Data = null,
            Errors = []
        });
    }
}
