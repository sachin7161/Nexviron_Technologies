
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.SiteSettings.DTOs;

public class SiteSettingCreateDto
{
    [Required, StringLength(200)]
    public string SiteTitle { get; set; } = string.Empty;

    [StringLength(500)]
    public string? MetaDescription { get; set; }

    [StringLength(500)]
    public string? FaviconUrl { get; set; }

    [StringLength(500)]
    public string? FooterText { get; set; }

    [EmailAddress, StringLength(254)]
    public string? ContactEmail { get; set; }

    public bool MaintenanceMode { get; set; }
}
