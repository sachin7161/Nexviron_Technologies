
namespace Nexviron.Domain.Entities;

public class JobApplication
{
    public int JobApplicationId { get; set; }
    public int JobPositionId { get; set; }
    public string ApplicantName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? CoverLetter { get; set; }
    public string ResumeFileName { get; set; } = string.Empty;
    public string Status { get; set; } = "Submitted";
    public string? AdminNotes { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime AppliedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
