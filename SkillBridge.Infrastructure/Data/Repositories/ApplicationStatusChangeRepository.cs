using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class ApplicationStatusChangeRepository : GenericRepository<ApplicationStatusChange>, IApplicationStatusChangeRepository
{
    public ApplicationStatusChangeRepository(AppDbContext context) : base(context)
    {
    }
}
