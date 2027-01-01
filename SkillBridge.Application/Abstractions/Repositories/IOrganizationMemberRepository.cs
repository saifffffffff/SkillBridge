using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface IOrganizationMemberRepository : IGenericRepository<OrganizationMember>
{
    Task<List<OrganizationMember>> GetMentorsAsync();
}
