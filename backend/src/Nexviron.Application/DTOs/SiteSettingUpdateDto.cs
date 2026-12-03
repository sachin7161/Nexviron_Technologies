
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.SiteSettings.DTOs;

public class SiteSettingUpdateDto : SiteSettingCreateDto
{
    [Required, Range(1, int.MaxValue)]
    public int SiteSettingsId { get; set; }

    public bool IsActive { get; set; }
}
