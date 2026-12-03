
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexviron.Application.DTOs;
using Nexviron.Application.Interfaces;
using Nexviron.Application.Services.DTOs;

namespace Nexviron.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IServiceService _service;
    private readonly ILogger<ServicesController> _logger;

    public ServicesController(
        IServiceService service,
        ILogger<ServicesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // --------------------------------------------
    // GET: api/Services
    // --------------------------------------------

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("GET all services called.");

        var result = await _service.GetAllAsync();

        return Ok(new ApiResponse<List<ServiceResponseDto>>
        {
            Success = true,
            Message = "Services fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // --------------------------------------------
    // GET: api/Services/1
    // --------------------------------------------

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation(
            "GET service called for ServiceId: {ServiceId}",
            id);

        var result = await _service.GetByIdAsync(id);

        if (result == null)
        {
            _logger.LogWarning(
                "Service with ServiceId {ServiceId} not found.",
                id);

            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Service not found.",
                Data = null,
                Errors = ["Service not found."]
            });
        }

        return Ok(new ApiResponse<ServiceResponseDto>
        {
            Success = true,
            Message = "Service fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // --------------------------------------------
    // POST: api/Services
    // --------------------------------------------

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create(
        [FromForm] ServiceCreateDto dto)
    {
        _logger.LogInformation(
            "POST service called. Title: {Title}",
            dto.Title);

        var result = await _service.CreateAsync(dto);

        _logger.LogInformation(
            "Service created successfully. ServiceId: {ServiceId}",
            result.ServiceId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.ServiceId },
            new ApiResponse<ServiceResponseDto>
            {
                Success = true,
                Message = "Service created successfully.",
                Data = result,
                Errors = []
            });
    }

    // --------------------------------------------
    // PUT: api/Services/1
    // --------------------------------------------

    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(
        int id,
        [FromForm] ServiceUpdateDto dto)
    {
        _logger.LogInformation(
            "PUT service called for ServiceId: {ServiceId}",
            id);

        if (id != dto.ServiceId)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Route ID and ServiceId do not match.",
                Data = null,
                Errors = ["Invalid ServiceId."]
            });
        }

        var result = await _service.UpdateAsync(dto);

        if (!result)
        {
            _logger.LogWarning(
                "Service with ServiceId {ServiceId} not found for update.",
                id);

            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Service not found.",
                Data = null,
                Errors = ["Service not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Service updated successfully.",
            Data = null,
            Errors = []
        });
    }

    // --------------------------------------------
    // DELETE: api/Services/1
    // --------------------------------------------

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation(
            "DELETE service called for ServiceId: {ServiceId}",
            id);

        var result = await _service.DeleteAsync(id);

        if (!result)
        {
            _logger.LogWarning(
                "Service with ServiceId {ServiceId} not found for deletion.",
                id);

            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Service not found.",
                Data = null,
                Errors = ["Service not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Service deleted successfully.",
            Data = null,
            Errors = []
        });
    }
}
