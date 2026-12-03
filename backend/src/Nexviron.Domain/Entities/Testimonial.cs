
namespace Nexviron.Domain.Entities;

public class Testimonial
{
    public int TestimonialId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string? Designation { get; set; }

    public string? CompanyName { get; set; }

    public string Review { get; set; } = string.Empty;

    public int Rating { get; set; } = 5;

    public string? ImageUrl { get; set; }

    public bool IsApproved { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
