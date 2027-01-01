using System.Linq.Expressions;
using SkillBridge.Domain.Entities.Teamwork;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface ITeamRepository : IGenericRepository<Team>
{
    Task<Team?> GetByProjectIdAsync(int projectId);
    Task<List<Team>> GetListAsync(Expression<Func<Team, bool>> filter);
}
