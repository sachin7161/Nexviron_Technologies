
using Nexviron.Application.JobApplications.DTOs;

namespace Nexviron.Application.Interfaces;

public interface IJobApplicationService
{
    Task<List<JobApplicationResponseDto>> GetAllAsync();
    Task<JobApplicationResponseDto?> GetByIdAsync(int id);
    Task<JobApplicationResponseDto> CreateAsync(JobApplicationCreateDto dto);
    Task<bool> UpdateAsync(JobApplicationUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<(byte[] Content, string ContentType, string FileName)?> GetResumeAsync(int id);
}
