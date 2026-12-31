using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Application.Features.Authentication.Services;

public interface IRegistrationService
{
    Task<Result<RegisterResponse>> RegisterStudentAsync(RegisterStudentRequest request, CancellationToken cancellationToken = default);
    Task<Result<RegisterResponse>> RegisterOrganizationMemberAsync(RegisterOrganizationMemberRequest request, CancellationToken cancellationToken = default);
}
