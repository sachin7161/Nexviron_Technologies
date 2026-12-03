
using Nexviron.Application.Projects.DTOs;

namespace Nexviron.Application.Interfaces;

public interface IProjectService
{
    Task<List<ProjectResponseDto>> GetAllAsync();

    Task<ProjectResponseDto?> GetByIdAsync(int projectId);

    Task<ProjectResponseDto?> GetBySlugAsync(string slug);

    Task<ProjectResponseDto> CreateAsync(ProjectCreateDto dto);

    Task<bool> UpdateAsync(ProjectUpdateDto dto);

    Task<bool> DeleteAsync(int projectId);
}
