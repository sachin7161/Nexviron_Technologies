
using Nexviron.Application.SiteSettings.DTOs;

namespace Nexviron.Application.Interfaces;

public interface ISiteSettingService
{
    Task<SiteSettingResponseDto?> GetAsync();
    Task<SiteSettingResponseDto> CreateAsync(SiteSettingCreateDto dto);
    Task<bool> UpdateAsync(SiteSettingUpdateDto dto);
}
