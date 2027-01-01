using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface IStudentRepository : IGenericRepository<Student>
{
    Task<Student?> GetWithProfileAsync(int userId);
}
