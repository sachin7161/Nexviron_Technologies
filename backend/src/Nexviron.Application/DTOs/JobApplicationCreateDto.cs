
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.JobApplications.DTOs;

public class JobApplicationCreateDto
{
    [Range(1, int.MaxValue)]
    public int JobPositionId { get; set; }

    [Required, StringLength(150)]
    public string ApplicantName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(3000)]
    public string? CoverLetter { get; set; }

    [Required]
    public IFormFile? Resume { get; set; }
}
