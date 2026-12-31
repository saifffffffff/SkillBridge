using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface IOrganizationMemberRepository : IGenericRepository<OrganizationMember>
{
    Task<OrganizationMember?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
}
