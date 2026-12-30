using SkillBridge.Application.Abstractions.Repositories;
using TaskEntity = SkillBridge.Domain.Entities.Teamwork.Task;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class TaskRepository : GenericRepository<TaskEntity>, ITaskRepository
{
    public TaskRepository(AppDbContext context) : base(context)
    {
    }
}
