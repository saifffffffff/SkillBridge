using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Domain.Enums;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Application.Features.Authentication.Services;

public class AuthService(IUserRepository users, IPasswordService passwords, ITokenGenerator tokens)
{
    /// <summary>Returns an unauthorized error when the email or password is wrong, or the account is not active.</summary>
    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
    {
        var user = await users.GetByEmailAsync(request.Email);

        if (user is null || !passwords.Verify(user, request.Password) || user.Status != AccountStatus.Active)
        {
            return Error.Unauthorized();
        }

        var token = tokens.Generate(user);

        return new LoginResponse(token.Value, token.ExpiresAt, user.Id, user.FullName, user.Role.ToString());
    }
}
