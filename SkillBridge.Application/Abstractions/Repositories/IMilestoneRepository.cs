using SkillBridge.Domain.Entities.Teamwork;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface IMilestoneRepository : IGenericRepository<Milestone>
{
    Task<Milestone?> GetWithDetailsAsync(int id);
    Task<List<Milestone>> GetByProjectIdAsync(int projectId);
}
