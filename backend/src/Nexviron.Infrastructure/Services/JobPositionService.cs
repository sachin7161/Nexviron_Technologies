
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nexviron.Application.Interfaces;
using Nexviron.Application.JobPositions.DTOs;
using Nexviron.Domain.Entities;
using Nexviron.Infrastructure.Persistence;

namespace Nexviron.Infrastructure.Services;

public class JobPositionService : IJobPositionService
{
    private readonly NexvironDbContext _context;
    private readonly ILogger<JobPositionService> _logger;

    public JobPositionService(
        NexvironDbContext context,
        ILogger<JobPositionService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<JobPositionResponseDto>> GetAllAsync(
        bool adminView = false)
    {
        var query = _context.JobPositions
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!adminView)
            query = query.Where(x => x.IsActive);

        var items = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Title)
            .ToListAsync();

        return items.Select(Map).ToList();
    }

    public async Task<JobPositionResponseDto?> GetByIdAsync(int id)
    {
        var item = await _context.JobPositions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.JobPositionId == id && !x.IsDeleted);

        return item == null ? null : Map(item);
    }

    public async Task<JobPositionResponseDto?> GetBySlugAsync(string slug)
    {
        var item = await _context.JobPositions
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Slug == slug && x.IsActive && !x.IsDeleted);

        return item == null ? null : Map(item);
    }

    public async Task<JobPositionResponseDto> CreateAsync(
        JobPositionCreateDto dto)
    {
        var slug = dto.Slug.Trim().ToLowerInvariant();

        if (await _context.JobPositions.AnyAsync(x => x.Slug == slug))
            throw new InvalidOperationException("This job slug already exists.");

        var item = new JobPosition
        {
            Title = dto.Title.Trim(),
            Slug = slug,
            Department = Clean(dto.Department),
            Location = Clean(dto.Location),
            EmploymentType = dto.EmploymentType,
            WorkMode = dto.WorkMode,
            Experience = Clean(dto.Experience),
            SalaryRange = Clean(dto.SalaryRange),
            ShortDescription = dto.ShortDescription.Trim(),
            Description = dto.Description.Trim(),
            Requirements = Clean(dto.Requirements),
            Responsibilities = Clean(dto.Responsibilities),
            DisplayOrder = dto.DisplayOrder,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.JobPositions.Add(item);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Job position created: {Id}", item.JobPositionId);
        return Map(item);
    }

    public async Task<bool> UpdateAsync(JobPositionUpdateDto dto)
    {
        var item = await _context.JobPositions.FirstOrDefaultAsync(x =>
            x.JobPositionId == dto.JobPositionId && !x.IsDeleted);

        if (item == null) return false;

        var slug = dto.Slug.Trim().ToLowerInvariant();

        if (await _context.JobPositions.AnyAsync(x =>
            x.JobPositionId != dto.JobPositionId && x.Slug == slug))
            throw new InvalidOperationException("This job slug already exists.");

        item.Title = dto.Title.Trim();
        item.Slug = slug;
        item.Department = Clean(dto.Department);
        item.Location = Clean(dto.Location);
        item.EmploymentType = dto.EmploymentType;
        item.WorkMode = dto.WorkMode;
        item.Experience = Clean(dto.Experience);
        item.SalaryRange = Clean(dto.SalaryRange);
        item.ShortDescription = dto.ShortDescription.Trim();
        item.Description = dto.Description.Trim();
        item.Requirements = Clean(dto.Requirements);
        item.Responsibilities = Clean(dto.Responsibilities);
        item.DisplayOrder = dto.DisplayOrder;
        item.IsActive = dto.IsActive;
        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _context.JobPositions.FirstOrDefaultAsync(x =>
            x.JobPositionId == id && !x.IsDeleted);

        if (item == null) return false;

        item.IsDeleted = true;
        item.IsActive = false;
        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static JobPositionResponseDto Map(JobPosition x) => new()
    {
        JobPositionId = x.JobPositionId,
        Title = x.Title,
        Slug = x.Slug,
        Department = x.Department,
        Location = x.Location,
        EmploymentType = x.EmploymentType,
        WorkMode = x.WorkMode,
        Experience = x.Experience,
        SalaryRange = x.SalaryRange,
        ShortDescription = x.ShortDescription,
        Description = x.Description,
        Requirements = x.Requirements,
        Responsibilities = x.Responsibilities,
        DisplayOrder = x.DisplayOrder,
        IsActive = x.IsActive,
        CreatedAt = x.CreatedAt,
        UpdatedAt = x.UpdatedAt
    };
}
