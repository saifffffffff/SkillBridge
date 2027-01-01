using TaskEntity = SkillBridge.Domain.Entities.Teamwork.Task;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface ITaskRepository : IGenericRepository<TaskEntity>
{
    Task<TaskEntity?> GetWithDetailsAsync(int id);
    Task<List<TaskEntity>> GetByStudentIdAsync(int studentId);
}
