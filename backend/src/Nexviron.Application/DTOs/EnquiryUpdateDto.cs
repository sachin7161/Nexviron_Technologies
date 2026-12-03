
using System.ComponentModel.DataAnnotations;

namespace Nexviron.Application.Enquiries.DTOs;

public class EnquiryUpdateDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int EnquiryId { get; set; }

    [Required]
    [RegularExpression(
        "^(New|InProgress|Responded|Closed)$",
        ErrorMessage = "Status must be New, InProgress, Responded or Closed.")]
    public string Status { get; set; } = "New";

    [StringLength(2000)]
    public string? AdminNotes { get; set; }
}
