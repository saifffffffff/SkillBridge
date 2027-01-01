using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class OrganizationMemberRepository(AppDbContext context) : GenericRepository<OrganizationMember>(context), IOrganizationMemberRepository
{
    public async Task<List<OrganizationMember>> GetMentorsAsync()
    {
        return await DbSet
            .Include(member => member.User)
            .Include(member => member.MentoredTeams).ThenInclude(team => team.Project)
            .Where(member => member.CanMentor)
            .OrderBy(member => member.User.FullName)
            .ToListAsync();
    }
}
