using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class StudentSkillRepository : GenericRepository<StudentSkill>, IStudentSkillRepository
{
    public StudentSkillRepository(AppDbContext context) : base(context)
    {
    }

    public override Task<StudentSkill?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("StudentSkill has a composite key (StudentId, SkillId).");
    }

    public async Task<StudentSkill?> GetByIdAsync(int studentId, int skillId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FindAsync(new object[] { studentId, skillId }, cancellationToken);
    }

    public override Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("StudentSkill has a composite key (StudentId, SkillId).");
    }

    public async Task<bool> ExistsAsync(int studentId, int skillId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FindAsync(new object[] { studentId, skillId }, cancellationToken) is not null;
    }
}
