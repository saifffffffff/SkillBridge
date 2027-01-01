using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Opportunities;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class BriefReviewRepository(AppDbContext context) : GenericRepository<BriefReview>(context), IBriefReviewRepository
{
    public async Task<List<BriefReview>> GetByProjectIdAsync(int projectId)
    {
        return await DbSet
            .AsNoTracking()
            .Include(review => review.Coordinator)
            .Where(review => review.ProjectId == projectId)
            .OrderBy(review => review.DecidedAt)
            .ToListAsync();
    }
}
