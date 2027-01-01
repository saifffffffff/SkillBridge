using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}
