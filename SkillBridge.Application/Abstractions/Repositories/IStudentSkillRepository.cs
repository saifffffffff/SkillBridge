using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface IStudentSkillRepository : IGenericRepository<StudentSkill>
{
    Task<StudentSkill?> GetByIdAsync(int studentId, int skillId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int studentId, int skillId, CancellationToken cancellationToken = default);
}
