
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nexviron.Application.Interfaces;
using Nexviron.Application.Services.DTOs;
using Nexviron.Domain.Entities;
using Nexviron.Infrastructure.Persistence;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace Nexviron.Infrastructure.Services;

public class ServiceService : IServiceService
{
    private readonly NexvironDbContext _context;
    private readonly ILogger<ServiceService> _logger;
    private readonly IWebHostEnvironment _environment;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ServiceService(
        NexvironDbContext context,
        ILogger<ServiceService> logger,
        IWebHostEnvironment environment,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _logger = logger;
        _environment = environment;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<ServiceResponseDto>> GetAllAsync()
    {
        var services = await _context.Services
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Title)
            .ToListAsync();

        return services.Select(MapToResponse).ToList();
    }

    public async Task<ServiceResponseDto?> GetByIdAsync(int serviceId)
    {
        var service = await _context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.ServiceId == serviceId &&
                !x.IsDeleted);

        return service == null ? null : MapToResponse(service);
    }

    public async Task<ServiceResponseDto> CreateAsync(
        ServiceCreateDto dto)
    {
        var title = dto.Title.Trim();
        var slug = GenerateSlug(title);

        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new InvalidOperationException(
                "A valid service title is required.");
        }

        if (await _context.Services.AnyAsync(x => x.Slug == slug))
        {
            throw new InvalidOperationException(
                $"Service with slug '{slug}' already exists.");
        }

        var service = new Service
        {
            Title = title,
            Slug = slug,
            ShortDescription = dto.ShortDescription?.Trim(),
            Description = dto.Description?.Trim(),
            DisplayOrder = dto.DisplayOrder,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = GetCurrentUserId()
        };

        if (dto.IconFile != null)
        {
            service.IconUrl = await SaveFileAsync(
                dto.IconFile, "icons");
        }

        if (dto.ImageFile != null)
        {
            service.ImageUrl = await SaveFileAsync(
                dto.ImageFile, "images");
        }

        try
        {
            await _context.Services.AddAsync(service);
            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteFile(service.IconUrl);
            DeleteFile(service.ImageUrl);
            throw;
        }

        _logger.LogInformation(
            "Service created. ServiceId: {ServiceId}",
            service.ServiceId);

        return MapToResponse(service);
    }

    public async Task<bool> UpdateAsync(ServiceUpdateDto dto)
    {
        var service = await _context.Services
            .FirstOrDefaultAsync(x =>
                x.ServiceId == dto.ServiceId &&
                !x.IsDeleted);

        if (service == null)
        {
            return false;
        }

        var title = dto.Title.Trim();
        var newSlug = GenerateSlug(title);

        if (string.IsNullOrWhiteSpace(newSlug))
        {
            throw new InvalidOperationException(
                "A valid service title is required.");
        }

        var duplicate = await _context.Services.AnyAsync(x =>
            x.ServiceId != dto.ServiceId &&
            x.Slug == newSlug);

        if (duplicate)
        {
            throw new InvalidOperationException(
                $"Service with slug '{newSlug}' already exists.");
        }

        var oldIcon = service.IconUrl;
        var oldImage = service.ImageUrl;

        string? newIcon = null;
        string? newImage = null;

        try
        {
            if (dto.IconFile != null)
            {
                newIcon = await SaveFileAsync(dto.IconFile, "icons");
            }

            if (dto.ImageFile != null)
            {
                newImage = await SaveFileAsync(dto.ImageFile, "images");
            }

            service.Title = title;
            service.Slug = newSlug;
            service.ShortDescription = dto.ShortDescription?.Trim();
            service.Description = dto.Description?.Trim();
            service.DisplayOrder = dto.DisplayOrder;
            service.IsActive = dto.IsActive;
            service.UpdatedAt = DateTime.UtcNow;
            service.UpdatedBy = GetCurrentUserId();

            if (newIcon != null)
            {
                service.IconUrl = newIcon;
            }

            if (newImage != null)
            {
                service.ImageUrl = newImage;
            }

            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteFile(newIcon);
            DeleteFile(newImage);
            throw;
        }

        if (newIcon != null)
        {
            DeleteFile(oldIcon);
        }

        if (newImage != null)
        {
            DeleteFile(oldImage);
        }

        _logger.LogInformation(
            "Service updated. ServiceId: {ServiceId}",
            service.ServiceId);

        return true;
    }

    public async Task<bool> DeleteAsync(int serviceId)
    {
        var service = await _context.Services
            .FirstOrDefaultAsync(x =>
                x.ServiceId == serviceId &&
                !x.IsDeleted);

        if (service == null)
        {
            return false;
        }

        service.IsDeleted = true;
        service.IsActive = false;
        service.UpdatedAt = DateTime.UtcNow;
        service.UpdatedBy = GetCurrentUserId();

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Service soft-deleted. ServiceId: {ServiceId}",
            serviceId);

        return true;
    }

    private async Task<string> SaveFileAsync(
        IFormFile file,
        string folderName)
    {
        if (file.Length == 0)
        {
            throw new InvalidOperationException(
                "Uploaded file cannot be empty.");
        }

        const long maxFileSize = 5 * 1024 * 1024;

        if (file.Length > maxFileSize)
        {
            throw new InvalidOperationException(
                "File size cannot exceed 5 MB.");
        }

        var extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        if (!allowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException(
                "Only JPG, JPEG, PNG and WEBP files are allowed.");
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
            "services",
            folderName);

        Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(folderPath, fileName);

        await using var stream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write);

        await file.CopyToAsync(stream);

        return $"/uploads/services/{folderName}/{fileName}";
    }

    private void DeleteFile(string? fileUrl)
    {
        if (string.IsNullOrWhiteSpace(fileUrl))
        {
            return;
        }

        var relativePath = fileUrl.TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        var webRoot = _environment.WebRootPath;

        if (string.IsNullOrWhiteSpace(webRoot))
        {
            webRoot = Path.Combine(
                _environment.ContentRootPath,
                "wwwroot");
        }

        var fullPath = Path.GetFullPath(
            Path.Combine(webRoot, relativePath));

        var uploadsRoot = Path.GetFullPath(
            Path.Combine(webRoot, "uploads", "services"))
            + Path.DirectorySeparatorChar;

        if (!fullPath.StartsWith(
                uploadsRoot,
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

    private static string GenerateSlug(string title)
    {
        return Regex.Replace(
                title.ToLowerInvariant().Trim(),
                @"[^a-z0-9]+",
                "-")
            .Trim('-');
    }

    private static ServiceResponseDto MapToResponse(Service service)
    {
        return new ServiceResponseDto
        {
            ServiceId = service.ServiceId,
            Title = service.Title,
            Slug = service.Slug,
            ShortDescription = service.ShortDescription,
            Description = service.Description,
            IconUrl = service.IconUrl,
            ImageUrl = service.ImageUrl,
            DisplayOrder = service.DisplayOrder,
            IsActive = service.IsActive,
            CreatedAt = service.CreatedAt,
            CreatedBy = service.CreatedBy,
            UpdatedAt = service.UpdatedAt,
            UpdatedBy = service.UpdatedBy
        };
    }
}
