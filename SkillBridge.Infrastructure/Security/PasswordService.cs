using Microsoft.AspNetCore.Identity;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Infrastructure.Security;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(User user, string password)
    {
        return _hasher.HashPassword(user, password);
    }

    public bool Verify(User user, string password)
    {
        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result != PasswordVerificationResult.Failed;
    }
}
