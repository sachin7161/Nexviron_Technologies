
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nexviron.Application.Interfaces;
using Nexviron.Application.Technologies.DTOs;
using Nexviron.Domain.Entities;
using Nexviron.Infrastructure.Persistence;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace Nexviron.Infrastructure.Services;

public class TechnologyService : ITechnologyService
{
    private readonly NexvironDbContext _context;
    private readonly ILogger<TechnologyService> _logger;
    private readonly IWebHostEnvironment _environment;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TechnologyService(
        NexvironDbContext context,
        ILogger<TechnologyService> logger,
        IWebHostEnvironment environment,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _logger = logger;
        _environment = environment;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<TechnologyResponseDto>> GetAllAsync()
    {
        var items = await _context.Technologies
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name)
            .ToListAsync();

        return items.Select(MapToResponse).ToList();
    }

    public async Task<TechnologyResponseDto?> GetByIdAsync(
        int technologyId)
    {
        var item = await _context.Technologies
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TechnologyId == technologyId &&
                !x.IsDeleted);

        return item == null ? null : MapToResponse(item);
    }

    public async Task<TechnologyResponseDto?> GetBySlugAsync(
        string slug)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        var item = await _context.Technologies
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Slug == normalizedSlug &&
                !x.IsDeleted &&
                x.IsActive);

        return item == null ? null : MapToResponse(item);
    }

    public async Task<TechnologyResponseDto> CreateAsync(
        TechnologyCreateDto dto)
    {
        var name = dto.Name.Trim();
        var slug = GenerateSlug(name);

        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new InvalidOperationException(
                "A valid technology name is required.");
        }

        var exists = await _context.Technologies
            .AnyAsync(x => x.Slug == slug);

        if (exists)
        {
            throw new InvalidOperationException(
                $"Technology slug '{slug}' already exists.");
        }

        var item = new Technology
        {
            Name = name,
            Slug = slug,
            Description = dto.Description?.Trim(),
            DisplayOrder = dto.DisplayOrder,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = GetCurrentUserId()
        };

        if (dto.IconFile != null)
        {
            item.IconUrl = await SaveIconAsync(dto.IconFile);
        }

        try
        {
            await _context.Technologies.AddAsync(item);
            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteIcon(item.IconUrl);
            throw;
        }

        _logger.LogInformation(
            "Technology created. TechnologyId: {TechnologyId}",
            item.TechnologyId);

        return MapToResponse(item);
    }

    public async Task<bool> UpdateAsync(
        TechnologyUpdateDto dto)
    {
        var item = await _context.Technologies
            .FirstOrDefaultAsync(x =>
                x.TechnologyId == dto.TechnologyId &&
                !x.IsDeleted);

        if (item == null)
        {
            return false;
        }

        var name = dto.Name.Trim();
        var newSlug = GenerateSlug(name);

        if (string.IsNullOrWhiteSpace(newSlug))
        {
            throw new InvalidOperationException(
                "A valid technology name is required.");
        }

        var duplicate = await _context.Technologies
            .AnyAsync(x =>
                x.TechnologyId != dto.TechnologyId &&
                x.Slug == newSlug);

        if (duplicate)
        {
            throw new InvalidOperationException(
                $"Technology slug '{newSlug}' already exists.");
        }

        var oldIconUrl = item.IconUrl;
        string? newIconUrl = null;

        if (dto.IconFile != null)
        {
            newIconUrl = await SaveIconAsync(dto.IconFile);
        }

        try
        {
            item.Name = name;
            item.Slug = newSlug;
            item.Description = dto.Description?.Trim();
            item.DisplayOrder = dto.DisplayOrder;
            item.IsActive = dto.IsActive;
            item.UpdatedAt = DateTime.UtcNow;
            item.UpdatedBy = GetCurrentUserId();

            if (newIconUrl != null)
            {
                item.IconUrl = newIconUrl;
            }

            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteIcon(newIconUrl);
            throw;
        }

        if (newIconUrl != null)
        {
            DeleteIcon(oldIconUrl);
        }

        _logger.LogInformation(
            "Technology updated. TechnologyId: {TechnologyId}",
            item.TechnologyId);

        return true;
    }

    public async Task<bool> DeleteAsync(int technologyId)
    {
        var item = await _context.Technologies
            .FirstOrDefaultAsync(x =>
                x.TechnologyId == technologyId &&
                !x.IsDeleted);

        if (item == null)
        {
            return false;
        }

        item.IsDeleted = true;
        item.IsActive = false;
        item.UpdatedAt = DateTime.UtcNow;
        item.UpdatedBy = GetCurrentUserId();

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Technology soft-deleted. TechnologyId: {TechnologyId}",
            technologyId);

        return true;
    }

    private async Task<string> SaveIconAsync(IFormFile icon)
    {
        if (icon.Length <= 0)
        {
            throw new InvalidOperationException(
                "Icon file cannot be empty.");
        }

        const long maxFileSize = 2 * 1024 * 1024;

        if (icon.Length > maxFileSize)
        {
            throw new InvalidOperationException(
                "Icon size cannot exceed 2 MB.");
        }

        var extension = Path.GetExtension(icon.FileName)
            .ToLowerInvariant();

        var allowedExtensions = new[]
        {
            ".png", ".jpg", ".jpeg", ".webp", ".svg"
        };

        if (!allowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException(
                "Only PNG, JPG, JPEG, WEBP and SVG icons are allowed.");
        }

        var webRoot = _environment.WebRootPath;

        if (string.IsNullOrWhiteSpace(webRoot))
        {
            webRoot = Path.Combine(
                _environment.ContentRootPath,
                "wwwroot");
        }

        var folderPath = Path.Combine(
            webRoot,
            "uploads",
            "technologies",
            "icons");

        Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(folderPath, fileName);

        await using var stream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write);

        await icon.CopyToAsync(stream);

        return $"/uploads/technologies/icons/{fileName}";
    }

    private void DeleteIcon(string? iconUrl)
    {
        if (string.IsNullOrWhiteSpace(iconUrl))
        {
            return;
        }

        var webRoot = _environment.WebRootPath;

        if (string.IsNullOrWhiteSpace(webRoot))
        {
            webRoot = Path.Combine(
                _environment.ContentRootPath,
                "wwwroot");
        }

        var relativePath = iconUrl.TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        var fullPath = Path.GetFullPath(
            Path.Combine(webRoot, relativePath));

        var allowedRoot = Path.GetFullPath(
            Path.Combine(webRoot, "uploads", "technologies", "icons"))
            + Path.DirectorySeparatorChar;

        if (!fullPath.StartsWith(
                allowedRoot,
                StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    private string? GetCurrentUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;

        return user?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user?.FindFirstValue("sub");
    }

    private static string GenerateSlug(string name)
    {
        return Regex.Replace(
                name.ToLowerInvariant().Trim(),
                @"[^a-z0-9]+",
                "-")
            .Trim('-');
    }

    private static TechnologyResponseDto MapToResponse(
        Technology item)
    {
        return new TechnologyResponseDto
        {
            TechnologyId = item.TechnologyId,
            Name = item.Name,
            Slug = item.Slug,
            Description = item.Description,
            IconUrl = item.IconUrl,
            DisplayOrder = item.DisplayOrder,
            IsActive = item.IsActive,
            CreatedAt = item.CreatedAt,
            CreatedBy = item.CreatedBy,
            UpdatedAt = item.UpdatedAt,
            UpdatedBy = item.UpdatedBy
        };
    }
}
