
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.Testimonials.DTOs;

public class TestimonialUpdateDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int TestimonialId { get; set; }

    [Required]
    [StringLength(150)]
    public string CustomerName { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Designation { get; set; }

    [StringLength(150)]
    public string? CompanyName { get; set; }

    [Required]
    [StringLength(2000, MinimumLength = 5)]
    public string Review { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    public IFormFile? ImageFile { get; set; }

    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; set; }

    public bool IsApproved { get; set; }

    public bool IsActive { get; set; }
}
