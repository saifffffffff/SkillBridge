using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Delivery;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class SubmissionItemRepository(AppDbContext context) : GenericRepository<SubmissionItem>(context), ISubmissionItemRepository
{
    public async Task<SubmissionItem?> GetWithTeamAsync(int id)
    {
        return await DbSet
            .Include(item => item.Submission.Task.Milestone.Project.Team!.Members).ThenInclude(member => member.Application)
            .FirstOrDefaultAsync(item => item.Id == id);
    }
}
