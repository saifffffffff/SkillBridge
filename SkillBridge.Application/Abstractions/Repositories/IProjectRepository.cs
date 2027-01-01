using System.Linq.Expressions;
using SkillBridge.Domain.Entities.Opportunities;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface IProjectRepository : IGenericRepository<Project>
{
    Task<Project?> GetWithDetailsAsync(int id);
    Task<List<Project>> GetListAsync(Expression<Func<Project, bool>> filter);
    Task<List<Project>> GetApprovedWithProgressAsync();
}
