using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Infrastructure.Security;

public class JwtTokenGenerator(IOptions<JwtOptions> options) : ITokenGenerator
{
    private readonly JwtOptions _options = options.Value;

    public AccessToken Generate(User user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_options.ExpiresInMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));

        List<Claim> claims =
        [
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim("name", user.FullName),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        ];

        // permissions 
        if (user.Role == UserRole.OrganizationMember)
        {
            if (user.OrganizationMember!.CanEmploy)
                claims.Add(new Claim(Permissions.ClaimType, Permissions.Employ));

            if (user.OrganizationMember!.CanMentor)
                claims.Add(new Claim(Permissions.ClaimType, Permissions.Mentor));
        }

        if (user.Role == UserRole.Coordinator && user.IsAdmin)
        {
            claims.Add(new Claim(Permissions.ClaimType, Permissions.RegisterMembers));
            claims.Add(new Claim(Permissions.ClaimType, Permissions.ManageSkills));
        }

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        };

        return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
    }
}
