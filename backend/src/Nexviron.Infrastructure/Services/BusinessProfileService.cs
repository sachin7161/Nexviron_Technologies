
using Microsoft.EntityFrameworkCore;
using Nexviron.Application.BusinessProfile.DTOs;
using Nexviron.Application.Interfaces;
using Nexviron.Domain.Entities;
using Nexviron.Infrastructure.Persistence;

namespace Nexviron.Infrastructure.Services;

public class BusinessProfileService : IBusinessProfileService
{
    private readonly NexvironDbContext _context;

    public BusinessProfileService(NexvironDbContext context)
    {
        _context = context;
    }

    public async Task<BusinessProfileResponseDto?> GetAsync()
    {
        var item = await _context.BusinessProfile
            .AsNoTracking()
            .OrderBy(x => x.BusinessProfileId)
            .FirstOrDefaultAsync(x => x.IsActive);

        return item == null ? null : Map(item);
    }

    public async Task<BusinessProfileResponseDto> CreateAsync(
        BusinessProfileCreateDto dto)
    {
        if (await _context.BusinessProfile.AnyAsync())
            throw new InvalidOperationException(
                "Business profile already exists. Update the existing profile.");

        var item = new BusinessProfile
        {
            CompanyName = dto.CompanyName.Trim(),
            Tagline = Clean(dto.Tagline),
            Description = Clean(dto.Description),
            LogoUrl = Clean(dto.LogoUrl),
            ContactEmail = Clean(dto.ContactEmail),
            ContactPhone = Clean(dto.ContactPhone),
            AlternatePhone = Clean(dto.AlternatePhone),
            Address = Clean(dto.Address),
            City = Clean(dto.City),
            State = Clean(dto.State),
            Country = Clean(dto.Country),
            PostalCode = Clean(dto.PostalCode),
            WebsiteUrl = Clean(dto.WebsiteUrl),
            LinkedInUrl = Clean(dto.LinkedInUrl),
            FacebookUrl = Clean(dto.FacebookUrl),
            InstagramUrl = Clean(dto.InstagramUrl),
            GitHubUrl = Clean(dto.GitHubUrl),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.BusinessProfile.Add(item);
        await _context.SaveChangesAsync();

        return Map(item);
    }

    public async Task<bool> UpdateAsync(BusinessProfileUpdateDto dto)
    {
        var item = await _context.BusinessProfile
            .FirstOrDefaultAsync(x =>
                x.BusinessProfileId == dto.BusinessProfileId);

        if (item == null)
            return false;

        item.CompanyName = dto.CompanyName.Trim();
        item.Tagline = Clean(dto.Tagline);
        item.Description = Clean(dto.Description);
        item.LogoUrl = Clean(dto.LogoUrl);
        item.ContactEmail = Clean(dto.ContactEmail);
        item.ContactPhone = Clean(dto.ContactPhone);
        item.AlternatePhone = Clean(dto.AlternatePhone);
        item.Address = Clean(dto.Address);
        item.City = Clean(dto.City);
        item.State = Clean(dto.State);
        item.Country = Clean(dto.Country);
        item.PostalCode = Clean(dto.PostalCode);
        item.WebsiteUrl = Clean(dto.WebsiteUrl);
        item.LinkedInUrl = Clean(dto.LinkedInUrl);
        item.FacebookUrl = Clean(dto.FacebookUrl);
        item.InstagramUrl = Clean(dto.InstagramUrl);
        item.GitHubUrl = Clean(dto.GitHubUrl);
        item.IsActive = dto.IsActive;
        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static BusinessProfileResponseDto Map(BusinessProfile x) => new()
    {
        BusinessProfileId = x.BusinessProfileId,
        CompanyName = x.CompanyName,
        Tagline = x.Tagline,
        Description = x.Description,
        LogoUrl = x.LogoUrl,
        ContactEmail = x.ContactEmail,
        ContactPhone = x.ContactPhone,
        AlternatePhone = x.AlternatePhone,
        Address = x.Address,
        City = x.City,
        State = x.State,
        Country = x.Country,
        PostalCode = x.PostalCode,
        WebsiteUrl = x.WebsiteUrl,
        LinkedInUrl = x.LinkedInUrl,
        FacebookUrl = x.FacebookUrl,
        InstagramUrl = x.InstagramUrl,
        GitHubUrl = x.GitHubUrl,
        IsActive = x.IsActive,
        CreatedAt = x.CreatedAt,
        UpdatedAt = x.UpdatedAt
    };
}
