using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.Services.DTOs;

public class ServiceUpdateDto
{
    [Required]
    public int ServiceId { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ShortDescription { get; set; }

    public string? Description { get; set; }

    public IFormFile? IconFile { get; set; }

    public IFormFile? ImageFile { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }
}
