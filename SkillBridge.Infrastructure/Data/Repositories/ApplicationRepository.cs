using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Enums;
using ApplicationEntity = SkillBridge.Domain.Entities.Opportunities.Application;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class ApplicationRepository(AppDbContext context) : GenericRepository<ApplicationEntity>(context), IApplicationRepository
{
    public async Task<ApplicationEntity?> GetWithDetailsAsync(int id)
    {
        return await WithDetails().FirstOrDefaultAsync(application => application.Id == id);
    }

    public async Task<List<ApplicationEntity>> GetListAsync(Expression<Func<ApplicationEntity, bool>> filter)
    {
        return await WithDetails()
            .Where(filter)
            .OrderByDescending(application => application.SubmittedAt)
            .ToListAsync();
    }

    public async Task<int> CountAcceptedAsync(int projectId)
    {
        return await DbSet.CountAsync(
            application => application.ProjectId == projectId && application.Status == ApplicationStatus.Accepted);
    }

    // AsSplitQuery: one small query for each list, instead of one big JOIN that repeats the rows.
    private IQueryable<ApplicationEntity> WithDetails()
    {
        return DbSet
            .Include(application => application.Project.Employer.Organization)
            .Include(application => application.Project.Skills)
            .Include(application => application.Student.User)
            .Include(application => application.Student.StudentSkills).ThenInclude(studentSkill => studentSkill.Skill)
            .Include(application => application.Student.StudentSkills).ThenInclude(studentSkill => studentSkill.SkillEvidences)
            .Include(application => application.Student.PriorProjects).ThenInclude(priorProject => priorProject.Skills)
            .Include(application => application.StatusChanges).ThenInclude(change => change.ChangedBy)
            .AsSplitQuery();
    }
}
