
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.JobPositions.DTOs;

public class JobPositionUpdateDto : JobPositionCreateDto
{
    [Required, Range(1, int.MaxValue)]
    public int JobPositionId { get; set; }

    public bool IsActive { get; set; }
}
