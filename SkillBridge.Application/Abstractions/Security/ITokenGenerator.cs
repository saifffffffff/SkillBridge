using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Application.Abstractions.Security;

public record AccessToken(string Value, DateTime ExpiresAt);

public interface ITokenGenerator
{
    AccessToken Generate(User user, string role);
}
