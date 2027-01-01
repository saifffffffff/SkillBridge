using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using TaskEntity = SkillBridge.Domain.Entities.Teamwork.Task;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class TaskRepository(AppDbContext context) : GenericRepository<TaskEntity>(context), ITaskRepository
{
    public async Task<TaskEntity?> GetWithDetailsAsync(int id)
    {
        return await DbSet
            .Include(task => task.Milestone.Project.Team!.Members).ThenInclude(member => member.Application)
            .Include(task => task.Assignee.Application.Student.User)
            .Include(task => task.Submissions).ThenInclude(submission => submission.Items)
            .Include(task => task.Submissions).ThenInclude(submission => submission.Review!.Mentor.User)
            .AsSplitQuery()
            .FirstOrDefaultAsync(task => task.Id == id);
    }

    public async Task<List<TaskEntity>> GetByStudentIdAsync(int studentId)
    {
        return await DbSet
            .Include(task => task.Milestone.Skills)
            .Include(task => task.Milestone.Project.Employer.Organization)
            .Include(task => task.Assignee)
            .Include(task => task.Submissions).ThenInclude(submission => submission.Items)
            .Include(task => task.Submissions).ThenInclude(submission => submission.Review)
            .AsSplitQuery()
            .Where(task => task.Assignee.Application.StudentId == studentId)
            .OrderBy(task => task.Deadline)
            .ToListAsync();
    }
}
