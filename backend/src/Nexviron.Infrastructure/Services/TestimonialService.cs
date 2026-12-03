
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Nexviron.Application.Interfaces;
using Nexviron.Application.Testimonials.DTOs;
using Nexviron.Domain.Entities;
using Nexviron.Infrastructure.Persistence;

namespace Nexviron.Infrastructure.Services;

public class TestimonialService : ITestimonialService
{
    private readonly NexvironDbContext _context;
    private readonly ILogger<TestimonialService> _logger;
    private readonly IWebHostEnvironment _environment;

    public TestimonialService(
        NexvironDbContext context,
        ILogger<TestimonialService> logger,
        IWebHostEnvironment environment)
    {
        _context = context;
        _logger = logger;
        _environment = environment;
    }

    public async Task<List<TestimonialResponseDto>> GetAllAsync(
        bool adminView = false)
    {
        var query = _context.Testimonials
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!adminView)
        {
            query = query.Where(x => x.IsApproved && x.IsActive);
        }

        var items = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync();

        return items.Select(MapToResponse).ToList();
    }

    public async Task<TestimonialResponseDto?> GetByIdAsync(
        int testimonialId)
    {
        var item = await _context.Testimonials
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TestimonialId == testimonialId &&
                !x.IsDeleted);

        return item == null ? null : MapToResponse(item);
    }

    public async Task<TestimonialResponseDto> CreateAsync(
        TestimonialCreateDto dto)
    {
        var item = new Testimonial
        {
            CustomerName = dto.CustomerName.Trim(),
            Designation = Clean(dto.Designation),
            CompanyName = Clean(dto.CompanyName),
            Review = dto.Review.Trim(),
            Rating = dto.Rating,
            DisplayOrder = dto.DisplayOrder,
            IsApproved = false,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        if (dto.ImageFile != null)
        {
            item.ImageUrl = await SaveImageAsync(dto.ImageFile);
        }

        try
        {
            await _context.Testimonials.AddAsync(item);
            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteImage(item.ImageUrl);
            throw;
        }

        _logger.LogInformation(
            "Testimonial created. TestimonialId: {TestimonialId}",
            item.TestimonialId);

        return MapToResponse(item);
    }

    public async Task<bool> UpdateAsync(
        TestimonialUpdateDto dto)
    {
        var item = await _context.Testimonials
            .FirstOrDefaultAsync(x =>
                x.TestimonialId == dto.TestimonialId &&
                !x.IsDeleted);

        if (item == null)
        {
            return false;
        }

        var oldImageUrl = item.ImageUrl;
        string? newImageUrl = null;

        if (dto.ImageFile != null)
        {
            newImageUrl = await SaveImageAsync(dto.ImageFile);
        }

        try
        {
            item.CustomerName = dto.CustomerName.Trim();
            item.Designation = Clean(dto.Designation);
            item.CompanyName = Clean(dto.CompanyName);
            item.Review = dto.Review.Trim();
            item.Rating = dto.Rating;
            item.DisplayOrder = dto.DisplayOrder;
            item.IsApproved = dto.IsApproved;
            item.IsActive = dto.IsActive;
            item.UpdatedAt = DateTime.UtcNow;

            if (newImageUrl != null)
            {
                item.ImageUrl = newImageUrl;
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
            "Testimonial updated. TestimonialId: {TestimonialId}",
            item.TestimonialId);

        return true;
    }

    public async Task<bool> DeleteAsync(int testimonialId)
    {
        var item = await _context.Testimonials
            .FirstOrDefaultAsync(x =>
                x.TestimonialId == testimonialId &&
                !x.IsDeleted);

        if (item == null)
        {
            return false;
        }

        item.IsDeleted = true;
        item.IsActive = false;
        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Testimonial soft-deleted. TestimonialId: {TestimonialId}",
            testimonialId);

        return true;
    }

    private async Task<string> SaveImageAsync(IFormFile image)
    {
        if (image.Length <= 0)
        {
            throw new InvalidOperationException(
                "Image file cannot be empty.");
        }

        const long maxFileSize = 2 * 1024 * 1024;

        if (image.Length > maxFileSize)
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
                _environment.ContentRootPath,
                "wwwroot");
        }

        var folderPath = Path.Combine(
            webRoot,
            "uploads",
            "testimonials");

        Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(folderPath, fileName);

        await using var stream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write);

        await image.CopyToAsync(stream);

        return $"/uploads/testimonials/{fileName}";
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
            Path.Combine(webRoot, "uploads", "testimonials"))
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

    private static TestimonialResponseDto MapToResponse(
        Testimonial item)
    {
        return new TestimonialResponseDto
        {
            TestimonialId = item.TestimonialId,
            CustomerName = item.CustomerName,
            Designation = item.Designation,
            CompanyName = item.CompanyName,
            Review = item.Review,
            Rating = item.Rating,
            ImageUrl = item.ImageUrl,
            IsApproved = item.IsApproved,
            IsActive = item.IsActive,
            DisplayOrder = item.DisplayOrder,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt
        };
    }
}
