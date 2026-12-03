
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nexviron.Application.Interfaces;
using Nexviron.Application.Projects.DTOs;
using Nexviron.Domain.Entities;
using Nexviron.Infrastructure.Persistence;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace Nexviron.Infrastructure.Services;

public class ProjectService : IProjectService
{
    private readonly NexvironDbContext _context;
    private readonly ILogger<ProjectService> _logger;
    private readonly IWebHostEnvironment _environment;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ProjectService(
        NexvironDbContext context,
        ILogger<ProjectService> logger,
        IWebHostEnvironment environment,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _logger = logger;
        _environment = environment;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<ProjectResponseDto>> GetAllAsync()
    {
        var projects = await _context.Projects
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Title)
            .ToListAsync();

        return projects.Select(MapToResponse).ToList();
    }

    public async Task<ProjectResponseDto?> GetByIdAsync(int projectId)
    {
        var project = await _context.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.ProjectId == projectId &&
                !x.IsDeleted);

        return project == null ? null : MapToResponse(project);
    }

    public async Task<ProjectResponseDto?> GetBySlugAsync(string slug)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        var project = await _context.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Slug == normalizedSlug &&
                !x.IsDeleted &&
                x.IsActive);

        return project == null ? null : MapToResponse(project);
    }

    public async Task<ProjectResponseDto> CreateAsync(
        ProjectCreateDto dto)
    {
        var title = dto.Title.Trim();
        var slug = GenerateSlug(title);

        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new InvalidOperationException(
                "A valid project title is required.");
        }

        // Slug is unique in SQL, including soft-deleted records.
        var slugExists = await _context.Projects
            .AnyAsync(x => x.Slug == slug);

        if (slugExists)
        {
            throw new InvalidOperationException(
                $"Project slug '{slug}' already exists. Use a different title.");
        }

        var project = new Project
        {
            Title = title,
            Slug = slug,
            ShortDescription = dto.ShortDescription?.Trim(),
            Description = dto.Description?.Trim(),
            ClientName = dto.ClientName?.Trim(),
            ProjectUrl = dto.ProjectUrl?.Trim(),
            DisplayOrder = dto.DisplayOrder,
            IsFeatured = dto.IsFeatured,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = GetCurrentUserId()
        };

        if (dto.ImageFile != null)
        {
            project.ImageUrl = await SaveImageAsync(dto.ImageFile);
        }

        try
        {
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteImage(project.ImageUrl);
            throw;
        }

        _logger.LogInformation(
            "Project created. ProjectId: {ProjectId}",
            project.ProjectId);

        return MapToResponse(project);
    }

    public async Task<bool> UpdateAsync(ProjectUpdateDto dto)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(x =>
                x.ProjectId == dto.ProjectId &&
                !x.IsDeleted);

        if (project == null)
        {
            return false;
        }

        var title = dto.Title.Trim();
        var newSlug = GenerateSlug(title);

        if (string.IsNullOrWhiteSpace(newSlug))
        {
            throw new InvalidOperationException(
                "A valid project title is required.");
        }

        var duplicateSlug = await _context.Projects
            .AnyAsync(x =>
                x.ProjectId != dto.ProjectId &&
                x.Slug == newSlug);

        if (duplicateSlug)
        {
            throw new InvalidOperationException(
                $"Project slug '{newSlug}' already exists.");
        }

        var oldImageUrl = project.ImageUrl;
        string? newImageUrl = null;

        if (dto.ImageFile != null)
        {
            newImageUrl = await SaveImageAsync(dto.ImageFile);
        }

        try
        {
            project.Title = title;
            project.Slug = newSlug;
            project.ShortDescription = dto.ShortDescription?.Trim();
            project.Description = dto.Description?.Trim();
            project.ClientName = dto.ClientName?.Trim();
            project.ProjectUrl = dto.ProjectUrl?.Trim();
            project.DisplayOrder = dto.DisplayOrder;
            project.IsFeatured = dto.IsFeatured;
            project.IsActive = dto.IsActive;
            project.UpdatedAt = DateTime.UtcNow;
            project.UpdatedBy = GetCurrentUserId();

            if (newImageUrl != null)
            {
                project.ImageUrl = newImageUrl;
            }

            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteImage(newImageUrl);
            throw;
        }

        if (newImageUrl != null)
        {
            DeleteImage(oldImageUrl);
        }

        _logger.LogInformation(
            "Project updated. ProjectId: {ProjectId}",
            project.ProjectId);

        return true;
    }

    public async Task<bool> DeleteAsync(int projectId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(x =>
                x.ProjectId == projectId &&
                !x.IsDeleted);

        if (project == null)
        {
            return false;
        }

        // Soft delete: keep the record and image for recovery.
        project.IsDeleted = true;
        project.IsActive = false;
        project.UpdatedAt = DateTime.UtcNow;
        project.UpdatedBy = GetCurrentUserId();

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Project soft-deleted. ProjectId: {ProjectId}",
            projectId);

        return true;
    }

    private async Task<string> SaveImageAsync(IFormFile image)
    {
        if (image.Length <= 0)
        {
            throw new InvalidOperationException(
                "Image file cannot be empty.");
        }

        const long maxFileSize = 5 * 1024 * 1024;

        if (image.Length > maxFileSize)
        {
            throw new InvalidOperationException(
                "Image size cannot exceed 5 MB.");
        }

        var extension = Path.GetExtension(image.FileName)
            .ToLowerInvariant();

        var allowedExtensions = new[]
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        if (!allowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException(
                "Only JPG, JPEG, PNG and WEBP images are allowed.");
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
            "projects",
            "images");

        Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(folderPath, fileName);

        await using var stream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write);

        await image.CopyToAsync(stream);

        return $"/uploads/projects/images/{fileName}";
    }

    private void DeleteImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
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

        var relativePath = imageUrl.TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        var fullPath = Path.GetFullPath(
            Path.Combine(webRoot, relativePath));

        var allowedRoot = Path.GetFullPath(
            Path.Combine(webRoot, "uploads", "projects", "images"))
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

    private static string GenerateSlug(string title)
    {
        return Regex.Replace(
                title.ToLowerInvariant().Trim(),
                @"[^a-z0-9]+",
                "-")
            .Trim('-');
    }

    private static ProjectResponseDto MapToResponse(Project project)
    {
        return new ProjectResponseDto
        {
            ProjectId = project.ProjectId,
            Title = project.Title,
            Slug = project.Slug,
            ShortDescription = project.ShortDescription,
            Description = project.Description,
            ClientName = project.ClientName,
            ProjectUrl = project.ProjectUrl,
            ImageUrl = project.ImageUrl,
            DisplayOrder = project.DisplayOrder,
            IsFeatured = project.IsFeatured,
            IsActive = project.IsActive,
            CreatedAt = project.CreatedAt,
            CreatedBy = project.CreatedBy,
            UpdatedAt = project.UpdatedAt,
            UpdatedBy = project.UpdatedBy
        };
    }
}
