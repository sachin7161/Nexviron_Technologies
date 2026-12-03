
using Microsoft.EntityFrameworkCore;
using Nexviron.Application.Interfaces;
using Nexviron.Application.SiteSettings.DTOs;
using Nexviron.Domain.Entities;
using Nexviron.Infrastructure.Persistence;

namespace Nexviron.Infrastructure.Services;

public class SiteSettingService : ISiteSettingService
{
    private readonly NexvironDbContext _context;

    public SiteSettingService(NexvironDbContext context)
    {
        _context = context;
    }

    public async Task<SiteSettingResponseDto?> GetAsync()
    {
        var item = await _context.SiteSettings
            .AsNoTracking()
            .OrderBy(x => x.SiteSettingsId)
            .FirstOrDefaultAsync(x => x.IsActive);

        return item == null ? null : Map(item);
    }

    public async Task<SiteSettingResponseDto> CreateAsync(
        SiteSettingCreateDto dto)
    {
        if (await _context.SiteSettings.AnyAsync())
            throw new InvalidOperationException(
                "Site settings already exist. Update the existing settings.");

        var item = new SiteSetting
        {
            SiteTitle = dto.SiteTitle.Trim(),
            MetaDescription = Clean(dto.MetaDescription),
            FaviconUrl = Clean(dto.FaviconUrl),
            FooterText = Clean(dto.FooterText),
            ContactEmail = Clean(dto.ContactEmail),
            MaintenanceMode = dto.MaintenanceMode,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.SiteSettings.Add(item);
        await _context.SaveChangesAsync();

        return Map(item);
    }

    public async Task<bool> UpdateAsync(SiteSettingUpdateDto dto)
    {
        var item = await _context.SiteSettings
            .FirstOrDefaultAsync(x =>
                x.SiteSettingsId == dto.SiteSettingsId);

        if (item == null)
            return false;

        item.SiteTitle = dto.SiteTitle.Trim();
        item.MetaDescription = Clean(dto.MetaDescription);
        item.FaviconUrl = Clean(dto.FaviconUrl);
        item.FooterText = Clean(dto.FooterText);
        item.ContactEmail = Clean(dto.ContactEmail);
        item.MaintenanceMode = dto.MaintenanceMode;
        item.IsActive = dto.IsActive;
        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static SiteSettingResponseDto Map(SiteSetting x) => new()
    {
        SiteSettingsId = x.SiteSettingsId,
        SiteTitle = x.SiteTitle,
        MetaDescription = x.MetaDescription,
        FaviconUrl = x.FaviconUrl,
        FooterText = x.FooterText,
        ContactEmail = x.ContactEmail,
        MaintenanceMode = x.MaintenanceMode,
        IsActive = x.IsActive,
        CreatedAt = x.CreatedAt,
        UpdatedAt = x.UpdatedAt
    };
}
