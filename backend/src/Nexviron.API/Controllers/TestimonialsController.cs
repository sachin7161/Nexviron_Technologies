
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexviron.Application.DTOs;
using Nexviron.Application.Interfaces;
using Nexviron.Application.Testimonials.DTOs;

namespace Nexviron.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestimonialsController : ControllerBase
{
    private readonly ITestimonialService _service;
    private readonly ILogger<TestimonialsController> _logger;

    public TestimonialsController(
        ITestimonialService service,
        ILogger<TestimonialsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // GET: api/Testimonials
    // Public: approved and active testimonials only.
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();

        return Ok(new ApiResponse<List<TestimonialResponseDto>>
        {
            Success = true,
            Message = "Testimonials fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // GET: api/Testimonials/admin/all
    // Admin: includes unapproved and inactive testimonials.
    [HttpGet("admin/all")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> GetAllForAdmin()
    {
        var result = await _service.GetAllAsync(adminView: true);

        return Ok(new ApiResponse<List<TestimonialResponseDto>>
        {
            Success = true,
            Message = "All testimonials fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // GET: api/Testimonials/1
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
                Message = "Testimonial not found.",
                Data = null,
                Errors = ["Testimonial not found."]
            });
        }

        return Ok(new ApiResponse<TestimonialResponseDto>
        {
            Success = true,
            Message = "Testimonial fetched successfully.",
            Data = result,
            Errors = []
        });
    }

    // POST: api/Testimonials
    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create(
        [FromForm] TestimonialCreateDto dto)
    {
        var result = await _service.CreateAsync(dto);

        _logger.LogInformation(
            "Testimonial created. TestimonialId: {TestimonialId}",
            result.TestimonialId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.TestimonialId },
            new ApiResponse<TestimonialResponseDto>
            {
                Success = true,
                Message = "Testimonial created successfully. Admin approval is required before public display.",
                Data = result,
                Errors = []
            });
    }

    // PUT: api/Testimonials/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(
        int id,
        [FromForm] TestimonialUpdateDto dto)
    {
        if (id != dto.TestimonialId)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "TestimonialId does not match.",
                Data = null,
                Errors = ["Route ID and TestimonialId must match."]
            });
        }

        var result = await _service.UpdateAsync(dto);

        if (!result)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Testimonial not found.",
                Data = null,
                Errors = ["Testimonial not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Testimonial updated successfully.",
            Data = null,
            Errors = []
        });
    }

    // DELETE: api/Testimonials/1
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
                Message = "Testimonial not found.",
                Data = null,
                Errors = ["Testimonial not found."]
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Testimonial deleted successfully.",
            Data = null,
            Errors = []
        });
    }
}
