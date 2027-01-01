using SkillBridge.Domain.Entities.Opportunities;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface IBriefReviewRepository : IGenericRepository<BriefReview>
{
    Task<List<BriefReview>> GetByProjectIdAsync(int projectId);
}
