
using Nexviron.Application.Enquiries.DTOs;

namespace Nexviron.Application.Interfaces;

public interface IEnquiryService
{
    Task<List<EnquiryResponseDto>> GetAllAsync();

    Task<EnquiryResponseDto?> GetByIdAsync(int enquiryId);

    Task<EnquiryResponseDto> CreateAsync(EnquiryCreateDto dto);

    Task<bool> UpdateAsync(EnquiryUpdateDto dto);

    Task<bool> DeleteAsync(int enquiryId);
}
