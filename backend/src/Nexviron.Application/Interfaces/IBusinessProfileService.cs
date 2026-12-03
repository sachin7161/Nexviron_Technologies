
using Nexviron.Application.BusinessProfile.DTOs;

namespace Nexviron.Application.Interfaces;

public interface IBusinessProfileService
{
    Task<BusinessProfileResponseDto?> GetAsync();
    Task<BusinessProfileResponseDto> CreateAsync(BusinessProfileCreateDto dto);
    Task<bool> UpdateAsync(BusinessProfileUpdateDto dto);
}
