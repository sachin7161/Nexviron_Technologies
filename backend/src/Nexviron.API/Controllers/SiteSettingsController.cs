
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexviron.Application.DTOs;
using Nexviron.Application.Interfaces;
using Nexviron.Application.SiteSettings.DTOs;

namespace Nexviron.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SiteSettingsController : ControllerBase
{
    private readonly ISiteSettingService _service;

    public SiteSettingsController(ISiteSettingService service)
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
                Message = "Site settings not found.",
                Data = null,
                Errors = ["Site settings not found."]
            });

        return Ok(new ApiResponse<SiteSettingResponseDto>
        {
            Success = true,
            Message = "Site settings fetched successfully.",
            Data = data,
            Errors = []
        });
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Create(SiteSettingCreateDto dto)
    {
        var data = await _service.CreateAsync(dto);

        return StatusCode(StatusCodes.Status201Created,
            new ApiResponse<SiteSettingResponseDto>
            {
                Success = true,
                Message = "Site settings created successfully.",
                Data = data,
                Errors = []
            });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Update(
        int id, SiteSettingUpdateDto dto)
    {
        if (id != dto.SiteSettingsId)
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "SiteSettingsId does not match.",
                Data = null,
                Errors = ["Route ID and SiteSettingsId must match."]
            });

        if (!await _service.UpdateAsync(dto))
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Site settings not found.",
                Data = null,
                Errors = ["Site settings not found."]
            });

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Site settings updated successfully.",
            Data = null,
            Errors = []
        });
    }
}
