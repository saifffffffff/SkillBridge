using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class StudentRepository(AppDbContext context) : GenericRepository<Student>(context), IStudentRepository
{
    public async Task<Student?> GetWithProfileAsync(int userId)
    {
        return await DbSet
            .Include(student => student.User)
            .Include(student => student.StudentSkills).ThenInclude(studentSkill => studentSkill.Skill)
            .Include(student => student.StudentSkills).ThenInclude(studentSkill => studentSkill.SkillEvidences)
            .Include(student => student.PriorProjects).ThenInclude(priorProject => priorProject.Skills)
            .AsSplitQuery()
            .FirstOrDefaultAsync(student => student.UserId == userId);
    }
}
