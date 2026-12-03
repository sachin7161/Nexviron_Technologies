
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.TeamMembers.DTOs;

public class TeamMemberUpdateDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int TeamMemberId { get; set; }

    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Designation { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? ShortBio { get; set; }

    [EmailAddress]
    [StringLength(254)]
    public string? Email { get; set; }

    [Url]
    [StringLength(500)]
    public string? LinkedInUrl { get; set; }

    [Url]
    [StringLength(500)]
    public string? GitHubUrl { get; set; }

    public IFormFile? ImageFile { get; set; }

    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }
}
