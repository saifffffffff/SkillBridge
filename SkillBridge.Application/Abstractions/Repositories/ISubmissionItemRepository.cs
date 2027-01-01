using SkillBridge.Domain.Entities.Delivery;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface ISubmissionItemRepository : IGenericRepository<SubmissionItem>
{
    Task<SubmissionItem?> GetWithTeamAsync(int id);
}
