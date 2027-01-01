using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Teamwork;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class TeamRepository(AppDbContext context) : GenericRepository<Team>(context), ITeamRepository
{
    public async Task<Team?> GetByProjectIdAsync(int projectId)
    {
        return await WithDetails().FirstOrDefaultAsync(team => team.ProjectId == projectId);
    }

    public async Task<List<Team>> GetListAsync(Expression<Func<Team, bool>> filter)
    {
        return await WithDetails()
            .Where(filter)
            .OrderByDescending(team => team.CreatedAt)
            .ToListAsync();
    }

    private IQueryable<Team> WithDetails()
    {
        return DbSet
            .Include(team => team.Project.CompletionCoordinator)
            .Include(team => team.Mentor!.User)
            .Include(team => team.Members).ThenInclude(member => member.Application.Student.User);
    }
}
