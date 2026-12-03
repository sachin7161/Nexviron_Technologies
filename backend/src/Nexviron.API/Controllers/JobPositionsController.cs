
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexviron.Application.DTOs;
using Nexviron.Application.Interfaces;
using Nexviron.Application.JobPositions.DTOs;

namespace Nexviron.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobPositionsController : ControllerBase
{
    private readonly IJobPositionService _service;

    public JobPositionsController(IJobPositionService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var data = await _service.GetAllAsync();

        return Ok(new ApiResponse<List<JobPositionResponseDto>>
        {
            Success = true,
            Message = "Job positions fetched successfully.",
            Data = data,
            Errors = []
        });
    }

    [HttpGet("admin/all")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> GetAllAdmin()
    {
        var data = await _service.GetAllAsync(adminView: true);

        return Ok(new ApiResponse<List<JobPositionResponseDto>>
        {
            Success = true,
            Message = "All job positions fetched successfully.",
            Data = data,
            Errors = []
        });
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var data = await _service.GetBySlugAsync(slug);

        if (data == null)
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Job position not found.",
                Data = null,
                Errors = ["Job position not found."]
            });

        return Ok(new ApiResponse<JobPositionResponseDto>
        {
            Success = true,
            Message = "Job position fetched successfully.",
            Data = data,
            Errors = []
        });
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _service.GetByIdAsync(id);

        if (data == null)
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Job position not found.",
                Data = null,
                Errors = ["Job position not found."]
            });

        return Ok(new ApiResponse<JobPositionResponseDto>
        {
            Success = true,
            Message = "Job position fetched successfully.",
            Data = data,
            Errors = []
        });
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Create(JobPositionCreateDto dto)
    {
        var data = await _service.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById),
            new { id = data.JobPositionId },
            new ApiResponse<JobPositionResponseDto>
            {
                Success = true,
                Message = "Job position created successfully.",
                Data = data,
                Errors = []
            });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Update(
        int id, JobPositionUpdateDto dto)
    {
        if (id != dto.JobPositionId)
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "JobPositionId does not match.",
                Data = null,
                Errors = ["Route ID and JobPositionId must match."]
            });

        if (!await _service.UpdateAsync(dto))
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Job position not found.",
                Data = null,
                Errors = ["Job position not found."]
            });

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Job position updated successfully.",
            Data = null,
            Errors = []
        });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _service.DeleteAsync(id))
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Job position not found.",
                Data = null,
                Errors = ["Job position not found."]
            });

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Job position deleted successfully.",
            Data = null,
            Errors = []
        });
    }
}
