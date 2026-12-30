using SkillBridge.Application.Features.Authentication.DTOs;

namespace SkillBridge.Application.Features.Authentication.Services;

public interface IRegistrationService
{
    Task<RegisterResult> RegisterStudentAsync(RegisterStudentRequest request, CancellationToken cancellationToken = default);
    Task<RegisterResult> RegisterOrganizationMemberAsync(RegisterOrganizationMemberRequest request, CancellationToken cancellationToken = default);
}
