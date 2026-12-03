
using Nexviron.Application.Testimonials.DTOs;

namespace Nexviron.Application.Interfaces;

public interface ITestimonialService
{
    Task<List<TestimonialResponseDto>> GetAllAsync(
        bool adminView = false);

    Task<TestimonialResponseDto?> GetByIdAsync(
        int testimonialId);

    Task<TestimonialResponseDto> CreateAsync(
        TestimonialCreateDto dto);

    Task<bool> UpdateAsync(
        TestimonialUpdateDto dto);

    Task<bool> DeleteAsync(int testimonialId);
}
