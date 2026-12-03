
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexviron.Application.DTOs;
using Nexviron.Application.Enquiries.DTOs;
using Nexviron.Application.Interfaces;

namespace Nexviron.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnquiriesController : ControllerBase
{
    private readonly IEnquiryService _service;
    private readonly ILogger<EnquiriesController> _logger;

    public EnquiriesController(
        IEnquiryService service,
        ILogger<EnquiriesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // GET: api/Enquiries
    [HttpGet]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();

        return Ok(new ApiResponse<List<EnquiryResponseDto>>
        {
            Success = true,
            Message = "Enquiries fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // GET: api/Enquiries/1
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
                Message = "Enquiry not found.",
                Data = null,
                Errors = ["Enquiry not found."]
            });
        }

        return Ok(new ApiResponse<EnquiryResponseDto>
        {
            Success = true,
            Message = "Enquiry fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // POST: api/Enquiries
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create(
        [FromBody] EnquiryCreateDto dto)
    {
        var result = await _service.CreateAsync(dto);

        _logger.LogInformation(
            "Public enquiry submitted. EnquiryId: {EnquiryId}",
            result.EnquiryId);

        return StatusCode(
            StatusCodes.Status201Created,
            new ApiResponse<EnquiryResponseDto>
            {
                Success = true,
                Message = "Enquiry submitted successfully.",
                Data = result,
                Errors = []
            });
    }

    // PUT: api/Enquiries/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] EnquiryUpdateDto dto)
    {
        if (id != dto.EnquiryId)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "EnquiryId does not match.",
                Data = null,
                Errors = ["Route ID and EnquiryId must match."]
            });
        }

        var result = await _service.UpdateAsync(dto);

        if (!result)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Enquiry not found.",
                Data = null,
                Errors = ["Enquiry not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Enquiry updated successfully.",
            Data = null,
            Errors = []
        });
    }

    // DELETE: api/Enquiries/1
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
                Message = "Enquiry not found.",
                Data = null,
                Errors = ["Enquiry not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Enquiry deleted successfully.",
            Data = null,
            Errors = []
        });
    }
}
