using SkillBridge.Domain.Entities.Portfolio;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface ISkillRepository : IGenericRepository<Skill>
{
    Task<List<Skill>> GetByIdsAsync(List<int> ids);
}
