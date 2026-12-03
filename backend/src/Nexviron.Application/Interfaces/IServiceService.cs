
using Nexviron.Application.Services.DTOs;

namespace Nexviron.Application.Interfaces;

public interface IServiceService
{
    Task<List<ServiceResponseDto>> GetAllAsync();

    Task<ServiceResponseDto?> GetByIdAsync(int serviceId);

    Task<ServiceResponseDto> CreateAsync(ServiceCreateDto dto);

    Task<bool> UpdateAsync(ServiceUpdateDto dto);

    Task<bool> DeleteAsync(int serviceId);
}
