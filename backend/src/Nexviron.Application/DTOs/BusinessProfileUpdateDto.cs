
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.BusinessProfile.DTOs;

public class BusinessProfileUpdateDto : BusinessProfileCreateDto
{
    [Required, Range(1, int.MaxValue)]
    public int BusinessProfileId { get; set; }

    public bool IsActive { get; set; }
}
