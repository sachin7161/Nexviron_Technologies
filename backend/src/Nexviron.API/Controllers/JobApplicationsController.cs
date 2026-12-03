
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexviron.Application.DTOs;
using Nexviron.Application.Interfaces;
using Nexviron.Application.JobApplications.DTOs;

namespace Nexviron.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobApplicationsController : ControllerBase
{
    private readonly IJobApplicationService _service;

    public JobApplicationsController(IJobApplicationService service)
    {
        _service = service;
    }

    [HttpPost]
    [AllowAnonymous]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create(
        [FromForm] JobApplicationCreateDto dto)
    {
        var data = await _service.CreateAsync(dto);

        return StatusCode(StatusCodes.Status201Created,
            new ApiResponse<JobApplicationResponseDto>
            {
                Success = true,
                Message = "Job application submitted successfully.",
                Data = data,
                Errors = []
            });
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> GetAll()
    {
        var data = await _service.GetAllAsync();

        return Ok(new ApiResponse<List<JobApplicationResponseDto>>
        {
            Success = true,
            Message = "Job applications fetched successfully.",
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
                Message = "Job application not found.",
                Data = null,
                Errors = ["Job application not found."]
            });

        return Ok(new ApiResponse<JobApplicationResponseDto>
        {
            Success = true,
            Message = "Job application fetched successfully.",
            Data = data,
            Errors = []
        });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Update(
        int id, JobApplicationUpdateDto dto)
    {
        if (id != dto.JobApplicationId)
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "JobApplicationId does not match.",
                Data = null,
                Errors = ["Route ID and JobApplicationId must match."]
            });

        if (!await _service.UpdateAsync(dto))
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Job application not found.",
                Data = null,
                Errors = ["Job application not found."]
            });

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Job application updated successfully.",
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
                Message = "Job application not found.",
                Data = null,
                Errors = ["Job application not found."]
            });

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Job application deleted successfully.",
            Data = null,
            Errors = []
        });
    }

    [HttpGet("{id:int}/resume")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> DownloadResume(int id)
    {
        var file = await _service.GetResumeAsync(id);

        if (file == null)
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Resume not found.",
                Data = null,
                Errors = ["Resume not found."]
            });

        return File(file.Value.Content,
            file.Value.ContentType,
            file.Value.FileName);
    }
}
