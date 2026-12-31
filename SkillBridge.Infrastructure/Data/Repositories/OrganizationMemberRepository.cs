using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class OrganizationMemberRepository : GenericRepository<OrganizationMember>, IOrganizationMemberRepository
{
    public OrganizationMemberRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<OrganizationMember?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(member => member.UserId == userId, cancellationToken);
    }
}
