using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Application.Abstractions.Security;

public interface IPasswordService
{
    string Hash(User user, string password);
    bool Verify(User user, string password);
}
