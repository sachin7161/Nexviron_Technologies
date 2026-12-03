
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.BusinessProfile.DTOs;

public class BusinessProfileCreateDto
{
    [Required, StringLength(200)]
    public string CompanyName { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Tagline { get; set; }

    public string? Description { get; set; }
    public string? LogoUrl { get; set; }

    [EmailAddress, StringLength(254)]
    public string? ContactEmail { get; set; }

    [StringLength(30)]
    public string? ContactPhone { get; set; }

    [StringLength(30)]
    public string? AlternatePhone { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? State { get; set; }

    [StringLength(100)]
    public string? Country { get; set; }

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [Url, StringLength(500)]
    public string? WebsiteUrl { get; set; }

    [Url, StringLength(500)]
    public string? LinkedInUrl { get; set; }

    [Url, StringLength(500)]
    public string? FacebookUrl { get; set; }

    [Url, StringLength(500)]
    public string? InstagramUrl { get; set; }

    [Url, StringLength(500)]
    public string? GitHubUrl { get; set; }
}
