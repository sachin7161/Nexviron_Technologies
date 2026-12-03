
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nexviron.Application.Interfaces;
using Nexviron.Application.JobApplications.DTOs;
using Nexviron.Domain.Entities;
using Nexviron.Infrastructure.Persistence;

namespace Nexviron.Infrastructure.Services;

public class JobApplicationService : IJobApplicationService
{
    private readonly NexvironDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<JobApplicationService> _logger;

    public JobApplicationService(
        NexvironDbContext context,
        IWebHostEnvironment environment,
        ILogger<JobApplicationService> logger)
    {
        _context = context;
        _environment = environment;
        _logger = logger;
    }

    public async Task<List<JobApplicationResponseDto>> GetAllAsync()
    {
        var items = await _context.JobApplications
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.AppliedAt)
            .ToListAsync();

        return items.Select(Map).ToList();
    }

    public async Task<JobApplicationResponseDto?> GetByIdAsync(int id)
    {
        var item = await _context.JobApplications.AsNoTracking()
            .FirstOrDefaultAsync(x => x.JobApplicationId == id && !x.IsDeleted);

        return item == null ? null : Map(item);
    }

    public async Task<JobApplicationResponseDto> CreateAsync(
        JobApplicationCreateDto dto)
    {
        var jobExists = await _context.JobPositions.AnyAsync(x =>
            x.JobPositionId == dto.JobPositionId &&
            x.IsActive && !x.IsDeleted);

        if (!jobExists)
            throw new InvalidOperationException(
                "The selected job position is unavailable.");

        var resume = dto.Resume
            ?? throw new InvalidOperationException("Resume is required.");

        if (resume.Length == 0 || resume.Length > 5 * 1024 * 1024)
            throw new InvalidOperationException(
                "Resume must be between 1 byte and 5 MB.");

        var extension = Path.GetExtension(resume.FileName).ToLowerInvariant();

        if (!new[] { ".pdf", ".doc", ".docx" }.Contains(extension))
            throw new InvalidOperationException(
                "Only PDF, DOC and DOCX resumes are allowed.");

        var folder = GetResumeFolder();
        Directory.CreateDirectory(folder);

        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(folder, storedFileName);

        await using (var stream = new FileStream(
            filePath, FileMode.CreateNew, FileAccess.Write))
        {
            await resume.CopyToAsync(stream);
        }

        var item = new JobApplication
        {
            JobPositionId = dto.JobPositionId,
            ApplicantName = dto.ApplicantName.Trim(),
            Email = dto.Email.Trim(),
            Phone = dto.Phone.Trim(),
            CoverLetter = Clean(dto.CoverLetter),
            ResumeFileName = storedFileName,
            Status = "Submitted",
            IsDeleted = false,
            AppliedAt = DateTime.UtcNow
        };

        try
        {
            _context.JobApplications.Add(item);
            await _context.SaveChangesAsync();
        }
        catch
        {
            if (File.Exists(filePath)) File.Delete(filePath);
            throw;
        }

        _logger.LogInformation(
            "Job application received. ID: {Id}", item.JobApplicationId);

        return Map(item);
    }

    public async Task<bool> UpdateAsync(JobApplicationUpdateDto dto)
    {
        var item = await _context.JobApplications.FirstOrDefaultAsync(x =>
            x.JobApplicationId == dto.JobApplicationId && !x.IsDeleted);

        if (item == null) return false;

        item.Status = dto.Status;
        item.AdminNotes = Clean(dto.AdminNotes);
        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _context.JobApplications.FirstOrDefaultAsync(x =>
            x.JobApplicationId == id && !x.IsDeleted);

        if (item == null) return false;

        item.IsDeleted = true;
        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(byte[] Content, string ContentType, string FileName)?>
        GetResumeAsync(int id)
    {
        var item = await _context.JobApplications.AsNoTracking()
            .FirstOrDefaultAsync(x => x.JobApplicationId == id && !x.IsDeleted);

        if (item == null) return null;

        var path = Path.Combine(GetResumeFolder(), item.ResumeFileName);
        if (!File.Exists(path)) return null;

        var contentType = Path.GetExtension(item.ResumeFileName).ToLowerInvariant()
            switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            _ => "application/octet-stream"
        };

        return (await File.ReadAllBytesAsync(path), contentType, item.ResumeFileName);
    }

    private string GetResumeFolder() =>
        Path.Combine(_environment.ContentRootPath, "App_Data", "Resumes");

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static JobApplicationResponseDto Map(JobApplication x) => new()
    {
        JobApplicationId = x.JobApplicationId,
        JobPositionId = x.JobPositionId,
        ApplicantName = x.ApplicantName,
        Email = x.Email,
        Phone = x.Phone,
        CoverLetter = x.CoverLetter,
        ResumeFileName = x.ResumeFileName,
        Status = x.Status,
        AdminNotes = x.AdminNotes,
        AppliedAt = x.AppliedAt,
        UpdatedAt = x.UpdatedAt
    };
}
