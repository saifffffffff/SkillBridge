using System.Linq.Expressions;
using ApplicationEntity = SkillBridge.Domain.Entities.Opportunities.Application;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface IApplicationRepository : IGenericRepository<ApplicationEntity>
{
    Task<ApplicationEntity?> GetWithDetailsAsync(int id);
    Task<List<ApplicationEntity>> GetListAsync(Expression<Func<ApplicationEntity, bool>> filter);
    Task<int> CountAcceptedAsync(int projectId);
}
