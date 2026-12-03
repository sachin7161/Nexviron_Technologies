
namespace Nexviron.Domain.Entities;

public class JobPosition
{
    public int JobPositionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Department { get; set; }
    public string? Location { get; set; }
    public string EmploymentType { get; set; } = "FullTime";
    public string WorkMode { get; set; } = "OnSite";
    public string? Experience { get; set; }
    public string? SalaryRange { get; set; }
    public string ShortDescription { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Requirements { get; set; }
    public string? Responsibilities { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
