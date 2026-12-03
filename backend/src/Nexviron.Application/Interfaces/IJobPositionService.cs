
using Nexviron.Application.JobPositions.DTOs;

namespace Nexviron.Application.Interfaces;

public interface IJobPositionService
{
    Task<List<JobPositionResponseDto>> GetAllAsync(bool adminView = false);
    Task<JobPositionResponseDto?> GetByIdAsync(int id);
    Task<JobPositionResponseDto?> GetBySlugAsync(string slug);
    Task<JobPositionResponseDto> CreateAsync(JobPositionCreateDto dto);
    Task<bool> UpdateAsync(JobPositionUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
