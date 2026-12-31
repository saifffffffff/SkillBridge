using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Application.Abstractions.Security;

public record AccessToken(string Value, DateTime ExpiresAt);

public interface ITokenGenerator
{
    Task<AccessToken> GenerateAsync(User user);
}
