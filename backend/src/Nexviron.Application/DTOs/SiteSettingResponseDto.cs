
namespace Nexviron.Application.SiteSettings.DTOs;

public class SiteSettingResponseDto
{
    public int SiteSettingsId { get; set; }
    public string SiteTitle { get; set; } = string.Empty;
    public string? MetaDescription { get; set; }
    public string? FaviconUrl { get; set; }
    public string? FooterText { get; set; }
    public string? ContactEmail { get; set; }
    public bool MaintenanceMode { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
  