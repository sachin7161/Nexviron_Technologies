
using Nexviron.Application.Technologies.DTOs;

namespace Nexviron.Application.Interfaces;

public interface ITechnologyService
{
    Task<List<TechnologyResponseDto>> GetAllAsync();

    Task<TechnologyResponseDto?> GetByIdAsync(int technologyId);

    Task<TechnologyResponseDto?> GetBySlugAsync(string slug);

    Task<TechnologyResponseDto> CreateAsync(
        TechnologyCreateDto dto);

    Task<bool> UpdateAsync(TechnologyUpdateDto dto);

    Task<bool> DeleteAsync(int technologyId);
}
