
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nexviron.Application.Enquiries.DTOs;
using Nexviron.Application.Interfaces;
using Nexviron.Domain.Entities;
using Nexviron.Infrastructure.Persistence;

namespace Nexviron.Infrastructure.Services;

public class EnquiryService : IEnquiryService
{
    private readonly NexvironDbContext _context;
    private readonly ILogger<EnquiryService> _logger;

    public EnquiryService(
        NexvironDbContext context,
        ILogger<EnquiryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<EnquiryResponseDto>> GetAllAsync()
    {
        var enquiries = await _context.Enquiries
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return enquiries.Select(MapToResponse).ToList();
    }

    public async Task<EnquiryResponseDto?> GetByIdAsync(
        int enquiryId)
    {
        var enquiry = await _context.Enquiries
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.EnquiryId == enquiryId &&
                !x.IsDeleted);

        return enquiry == null
            ? null
            : MapToResponse(enquiry);
    }

    public async Task<EnquiryResponseDto> CreateAsync(
        EnquiryCreateDto dto)
    {
        var enquiry = new Enquiry
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(dto.Phone)
                ? null
                : dto.Phone.Trim(),
            CompanyName = string.IsNullOrWhiteSpace(dto.CompanyName)
                ? null
                : dto.CompanyName.Trim(),
            Subject = dto.Subject.Trim(),
            Message = dto.Message.Trim(),
            Status = "New",
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Enquiries.AddAsync(enquiry);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Enquiry created. EnquiryId: {EnquiryId}",
            enquiry.EnquiryId);

        return MapToResponse(enquiry);
    }

    public async Task<bool> UpdateAsync(
        EnquiryUpdateDto dto)
    {
        var enquiry = await _context.Enquiries
            .FirstOrDefaultAsync(x =>
                x.EnquiryId == dto.EnquiryId &&
                !x.IsDeleted);

        if (enquiry == null)
        {
            return false;
        }

        enquiry.Status = dto.Status;
        enquiry.AdminNotes = string.IsNullOrWhiteSpace(dto.AdminNotes)
            ? null
            : dto.AdminNotes.Trim();

        enquiry.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Enquiry updated. EnquiryId: {EnquiryId}",
            enquiry.EnquiryId);

        return true;
    }

    public async Task<bool> DeleteAsync(int enquiryId)
    {
        var enquiry = await _context.Enquiries
            .FirstOrDefaultAsync(x =>
                x.EnquiryId == enquiryId &&
                !x.IsDeleted);

        if (enquiry == null)
        {
            return false;
        }

        // Soft delete: preserve the enquiry record.
        enquiry.IsDeleted = true;
        enquiry.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Enquiry soft-deleted. EnquiryId: {EnquiryId}",
            enquiryId);

        return true;
    }

    private static EnquiryResponseDto MapToResponse(
        Enquiry enquiry)
    {
        return new EnquiryResponseDto
        {
            EnquiryId = enquiry.EnquiryId,
            Name = enquiry.Name,
            Email = enquiry.Email,
            Phone = enquiry.Phone,
            CompanyName = enquiry.CompanyName,
            Subject = enquiry.Subject,
            Message = enquiry.Message,
            Status = enquiry.Status,
            AdminNotes = enquiry.AdminNotes,
            CreatedAt = enquiry.CreatedAt,
            UpdatedAt = enquiry.UpdatedAt
        };
    }
}
