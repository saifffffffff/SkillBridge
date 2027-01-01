using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Teamwork;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class MilestoneRepository(AppDbContext context) : GenericRepository<Milestone>(context), IMilestoneRepository
{
    public async Task<Milestone?> GetWithDetailsAsync(int id)
    {
        return await WithDetails().FirstOrDefaultAsync(milestone => milestone.Id == id);
    }

    public async Task<List<Milestone>> GetByProjectIdAsync(int projectId)
    {
        return await WithDetails()
            .Where(milestone => milestone.ProjectId == projectId)
            .OrderBy(milestone => milestone.DueDate)
            .ToListAsync();
    }

    private IQueryable<Milestone> WithDetails()
    {
        return DbSet
            .Include(milestone => milestone.Tasks).ThenInclude(task => task.Assignee.Application.Student.User)
            .Include(milestone => milestone.Skills)
            .AsSplitQuery();
    }
}
