using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class UserRepository(AppDbContext context) : GenericRepository<User>(context), IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email)
    {
        return await DbSet
            .Include(user => user.OrganizationMember)
            .FirstOrDefaultAsync(user => user.Email == email);
    }
}
