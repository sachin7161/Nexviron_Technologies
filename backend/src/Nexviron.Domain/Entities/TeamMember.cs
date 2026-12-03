
namespace Nexviron.Domain.Entities;

public class TeamMember
{
    public int TeamMemberId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Designation { get; set; } = string.Empty;

    public string? ShortBio { get; set; }

    public string? Email { get; set; }

    public string? LinkedInUrl { get; set; }

    public string? GitHubUrl { get; set; }

    public string? ImageUrl { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
