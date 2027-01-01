using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Portfolio;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class SkillRepository(AppDbContext context) : GenericRepository<Skill>(context), ISkillRepository
{
    public async Task<List<Skill>> GetByIdsAsync(List<int> ids)
    {
        return await DbSet.Where(skill => ids.Contains(skill.Id)).ToListAsync();
    }
}
