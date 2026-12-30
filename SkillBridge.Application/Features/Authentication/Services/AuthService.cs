using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Common;
using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Application.Features.Authentication.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordService _passwords;
    private readonly ITokenGenerator _tokens;

    public AuthService(IUserRepository users, IPasswordService passwords, ITokenGenerator tokens)
    {
        _users = users;
        _passwords = passwords;
        _tokens = tokens;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null || !_passwords.Verify(user, request.Password))
        {
            return null;
        }

        if (user.Status != AccountStatus.Active)
        {
            return null;
        }

        var role = AppRoles.For(user);
        var token = _tokens.Generate(user, role);

        return new LoginResponse(token.Value, token.ExpiresAt, user.Id, user.FullName, role);
    }
}
