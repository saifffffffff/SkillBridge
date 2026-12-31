using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Domain.Enums;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Application.Features.Authentication.Services;

public class AuthService(IUserRepository users , IOrganizationMemberRepository organizationMemberRepository,IPasswordService passwords , ITokenGenerator tokens) : IAuthService
{
    

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await users.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null || !passwords.Verify(user, request.Password))
        {
            return Error.Unauthorized();
        }

        if (user.Status != AccountStatus.Active)
        {
            return Error.Unauthorized();
        }

        if (user.Role == UserRole.OrganizationMember)
            user.OrganizationMember = await organizationMemberRepository.GetByUserIdAsync(user.Id);
        
        var token = await tokens.GenerateAsync(user);

        return new LoginResponse(token.Value, token.ExpiresAt, user.Id, user.FullName, user.Role.ToString() );

    }
}
