
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.Projects.DTOs;

public class ProjectUpdateDto
{
    [Required]
    public int ProjectId { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ShortDescription { get; set; }

    public string? Description { get; set; }

    [StringLength(150)]
    public string? ClientName { get; set; }

    [Url]
    [StringLength(500)]
    public string? ProjectUrl { get; set; }

    public IFormFile? ImageFile { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; }
}
