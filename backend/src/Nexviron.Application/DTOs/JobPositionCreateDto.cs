
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.JobPositions.DTOs;

public class JobPositionCreateDto
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(220)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Department { get; set; }

    [StringLength(150)]
    public string? Location { get; set; }

    [Required]
    [RegularExpression("^(FullTime|PartTime|Contract|Internship)$")]
    public string EmploymentType { get; set; } = "FullTime";

    [Required]
    [RegularExpression("^(OnSite|Remote|Hybrid)$")]
    public string WorkMode { get; set; } = "OnSite";

    [StringLength(100)]
    public string? Experience { get; set; }

    [StringLength(100)]
    public string? SalaryRange { get; set; }

    [Required, StringLength(500)]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public string? Requirements { get; set; }
    public string? Responsibilities { get; set; }

    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; set; }
}
