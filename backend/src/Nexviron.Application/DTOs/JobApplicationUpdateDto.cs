
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.JobApplications.DTOs;

public class JobApplicationUpdateDto
{
    [Required, Range(1, int.MaxValue)]
    public int JobApplicationId { get; set; }

    [Required]
    [RegularExpression("^(Submitted|UnderReview|Shortlisted|Interview|Selected|Rejected)$")]
    public string Status { get; set; } = "Submitted";

    [StringLength(2000)]
    public string? AdminNotes { get; set; }
}
