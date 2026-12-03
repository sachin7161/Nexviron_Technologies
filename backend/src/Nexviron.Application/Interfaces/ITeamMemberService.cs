
using Nexviron.Application.TeamMembers.DTOs;

namespace Nexviron.Application.Interfaces;

public interface ITeamMemberService
{
    Task<List<TeamMemberResponseDto>> GetAllAsync(
        bool adminView = false);

    Task<TeamMemberResponseDto?> GetByIdAsync(int teamMemberId);

    Task<TeamMemberResponseDto> CreateAsync(
        TeamMemberCreateDto dto);

    Task<bool> UpdateAsync(TeamMemberUpdateDto dto);

    Task<bool> DeleteAsync(int teamMemberId);
}
