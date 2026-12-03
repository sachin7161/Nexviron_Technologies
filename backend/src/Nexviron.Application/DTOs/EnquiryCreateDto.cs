
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.Enquiries.DTOs;

public class EnquiryCreateDto
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(150)]
    public string? CompanyName { get; set; }

    [Required]
    [StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [StringLength(3000, MinimumLength = 10)]
    public string Message { get; set; } = string.Empty;
}
