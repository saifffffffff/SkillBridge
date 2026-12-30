using SkillBridge.Application.Abstractions.Repositories;
using ApplicationEntity = SkillBridge.Domain.Entities.Opportunities.Application;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class ApplicationRepository : GenericRepository<ApplicationEntity>, IApplicationRepository
{
    public ApplicationRepository(AppDbContext context) : base(context)
    {
    }
}
