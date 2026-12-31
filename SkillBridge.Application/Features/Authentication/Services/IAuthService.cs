using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Application.Features.Authentication.Services;

public interface IAuthService
{
    /// <summary>Returns an unauthorized error when the email or password is wrong, or the account is not active.</summary>
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
