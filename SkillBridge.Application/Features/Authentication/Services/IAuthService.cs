using SkillBridge.Application.Features.Authentication.DTOs;

namespace SkillBridge.Application.Features.Authentication.Services;

public interface IAuthService
{
    /// <summary>Returns null when the email or password is wrong, or the account is not active.</summary>
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
