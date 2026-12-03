
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexviron.Application.BusinessProfile.DTOs;
using Nexviron.Application.DTOs;
using Nexviron.Application.Interfaces;

namespace Nexviron.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BusinessProfileController : ControllerBase
{
    private readonly IBusinessProfileService _service;

    public BusinessProfileController(IBusinessProfileService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Get()
    {
        var data = await _service.GetAsync();

        if (data == null)
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Business profile not found.",
                Data = null,
                Errors = ["Business profile not found."]
            });

        return Ok(new ApiResponse<BusinessProfileResponseDto>
        {
            Success = true,
            Message = "Business profile fetched successfully.",
            Data = data,
            Errors = []
        });
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Create(BusinessProfileCreateDto dto)
    {
        var data = await _service.CreateAsync(dto);

        return StatusCode(StatusCodes.Status201Created,
            new ApiResponse<BusinessProfileResponseDto>
            {
                Success = true,
                Message = "Business profile created successfully.",
                Data = data,
                Errors = []
            });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Update(
        int id, BusinessProfileUpdateDto dto)
    {
        if (id != dto.BusinessProfileId)
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "BusinessProfileId does not match.",
                Data = null,
                Errors = ["Route ID and BusinessProfileId must match."]
            });

        if (!await _service.UpdateAsync(dto))
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Business profile not found.",
                Data = null,
                Errors = ["Business profile not found."]
            });

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Business profile updated successfully.",
            Data = null,
            Errors = []
        });
    }
}
