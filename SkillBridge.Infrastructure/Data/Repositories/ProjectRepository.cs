using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class ProjectRepository(AppDbContext context) : GenericRepository<Project>(context), IProjectRepository
{
    public async Task<Project?> GetWithDetailsAsync(int id)
    {
        return await DbSet
            .Include(project => project.Employer.Organization)
            .Include(project => project.Skills)
            .Include(project => project.Team)
            .FirstOrDefaultAsync(project => project.Id == id);
    }

    public async Task<List<Project>> GetListAsync(Expression<Func<Project, bool>> filter)
    {
        return await DbSet
            .AsNoTracking()
            .Include(project => project.Employer.Organization)
            .Include(project => project.Skills)
            .Where(filter)
            .OrderByDescending(project => project.CreatedAt)
            .ToListAsync();
    }

    /// <summary>The approved projects with everything the coordinator dashboard counts.</summary>
    public async Task<List<Project>> GetApprovedWithProgressAsync()
    {
        return await DbSet
            .AsNoTracking()
            .Include(project => project.Employer.Organization)
            .Include(project => project.Team!.Members).ThenInclude(member => member.Application)
            .Include(project => project.Milestones).ThenInclude(milestone => milestone.Tasks)
                .ThenInclude(task => task.Submissions).ThenInclude(submission => submission.Review)
            .AsSplitQuery()
            .Where(project => project.Status == ProjectStatus.Published
                || project.Status == ProjectStatus.Archived
                || project.Status == ProjectStatus.Completed)
            .OrderByDescending(project => project.CreatedAt)
            .ToListAsync();
    }
}
