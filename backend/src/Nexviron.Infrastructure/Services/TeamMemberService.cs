
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nexviron.Application.Interfaces;
using Nexviron.Application.TeamMembers.DTOs;
using Nexviron.Domain.Entities;
using Nexviron.Infrastructure.Persistence;

namespace Nexviron.Infrastructure.Services;

public class TeamMemberService : ITeamMemberService
{
    private readonly NexvironDbContext _context;
    private readonly ILogger<TeamMemberService> _logger;
    private readonly IWebHostEnvironment _environment;

    public TeamMemberService(
        NexvironDbContext context,
        ILogger<TeamMemberService> logger,
        IWebHostEnvironment environment)
    {
        _context = context;
        _logger = logger;
        _environment = environment;
    }

    public async Task<List<TeamMemberResponseDto>> GetAllAsync(
        bool adminView = false)
    {
        var query = _context.TeamMembers
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!adminView)
        {
            query = query.Where(x => x.IsActive);
        }

        var members = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.FullName)
            .ToListAsync();

        return members.Select(MapToResponse).ToList();
    }

    public async Task<TeamMemberResponseDto?> GetByIdAsync(
        int teamMemberId)
    {
        var member = await _context.TeamMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TeamMemberId == teamMemberId &&
                !x.IsDeleted);

        return member == null ? null : MapToResponse(member);
    }

    public async Task<TeamMemberResponseDto> CreateAsync(
        TeamMemberCreateDto dto)
    {
        var member = new TeamMember
        {
            FullName = dto.FullName.Trim(),
            Designation = dto.Designation.Trim(),
            ShortBio = Clean(dto.ShortBio),
            Email = Clean(dto.Email),
            LinkedInUrl = Clean(dto.LinkedInUrl),
            GitHubUrl = Clean(dto.GitHubUrl),
            DisplayOrder = dto.DisplayOrder,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        if (dto.ImageFile != null)
        {
            member.ImageUrl = await SaveImageAsync(dto.ImageFile);
        }

        try
        {
            await _context.TeamMembers.AddAsync(member);
            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteImage(member.ImageUrl);
            throw;
        }

        _logger.LogInformation(
            "Team member created. ID: {TeamMemberId}",
            member.TeamMemberId);

        return MapToResponse(member);
    }

    public async Task<bool> UpdateAsync(TeamMemberUpdateDto dto)
    {
        var member = await _context.TeamMembers
            .FirstOrDefaultAsync(x =>
                x.TeamMemberId == dto.TeamMemberId &&
                !x.IsDeleted);

        if (member == null)
        {
            return false;
        }

        var oldImageUrl = member.ImageUrl;
        string? newImageUrl = null;

        if (dto.ImageFile != null)
        {
            newImageUrl = await SaveImageAsync(dto.ImageFile);
        }

        try
        {
            member.FullName = dto.FullName.Trim();
            member.Designation = dto.Designation.Trim();
            member.ShortBio = Clean(dto.ShortBio);
            member.Email = Clean(dto.Email);
            member.LinkedInUrl = Clean(dto.LinkedInUrl);
            member.GitHubUrl = Clean(dto.GitHubUrl);
            member.DisplayOrder = dto.DisplayOrder;
            member.IsActive = dto.IsActive;
            member.UpdatedAt = DateTime.UtcNow;

            if (newImageUrl != null)
            {
                member.ImageUrl = newImageUrl;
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
            "Team member updated. ID: {TeamMemberId}",
            member.TeamMemberId);

        return true;
    }

    public async Task<bool> DeleteAsync(int teamMemberId)
    {
        var member = await _context.TeamMembers
            .FirstOrDefaultAsync(x =>
                x.TeamMemberId == teamMemberId &&
                !x.IsDeleted);

        if (member == null)
        {
            return false;
        }

        member.IsDeleted = true;
        member.IsActive = false;
        member.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Team member soft-deleted. ID: {TeamMemberId}",
            teamMemberId);

        return true;
    }

    private async Task<string> SaveImageAsync(
        Microsoft.AspNetCore.Http.IFormFile image)
    {
        if (image.Length <= 0)
        {
            throw new InvalidOperationException(
                "Image file cannot be empty.");
        }

        const long maxSize = 2 * 1024 * 1024;

        if (image.Length > maxSize)
        {
            throw new InvalidOperationException(
                "Image size cannot exceed 2 MB.");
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
                _environment.ContentRootPath, "wwwroot");
        }

        var folderPath = Path.Combine(
            webRoot, "uploads", "team");

        Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(folderPath, fileName);

        await using var stream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write);

        await image.CopyToAsync(stream);

        return $"/uploads/team/{fileName}";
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
                _environment.ContentRootPath, "wwwroot");
        }

        var relativePath = imageUrl.TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        var fullPath = Path.GetFullPath(
            Path.Combine(webRoot, relativePath));

        var allowedRoot = Path.GetFullPath(
            Path.Combine(webRoot, "uploads", "team"))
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

    private static string? Clean(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static TeamMemberResponseDto MapToResponse(
        TeamMember member)
    {
        return new TeamMemberResponseDto
        {
            TeamMemberId = member.TeamMemberId,
            FullName = member.FullName,
            Designation = member.Designation,
            ShortBio = member.ShortBio,
            Email = member.Email,
            LinkedInUrl = member.LinkedInUrl,
            GitHubUrl = member.GitHubUrl,
            ImageUrl = member.ImageUrl,
            DisplayOrder = member.DisplayOrder,
            IsActive = member.IsActive,
            CreatedAt = member.CreatedAt,
            UpdatedAt = member.UpdatedAt
        };
    }
}
