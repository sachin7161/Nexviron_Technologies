
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.Technologies.DTOs;

public class TechnologyUpdateDto
{
    [Required]
    public int TechnologyId { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public IFormFile? IconFile { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }
}
