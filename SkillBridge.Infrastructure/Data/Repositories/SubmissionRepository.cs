using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Delivery;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class SubmissionRepository(AppDbContext context) : GenericRepository<Submission>(context), ISubmissionRepository
{
    public async Task<Submission?> GetWithDetailsAsync(int id)
    {
        return await WithDetails().FirstOrDefaultAsync(submission => submission.Id == id);
    }

    public async Task<List<Submission>> GetWaitingForReviewAsync(int mentorId)
    {
        return await WithDetails()
            .Where(submission => submission.Review == null && submission.Task.Milestone.Project.Team!.MentorId == mentorId)
            .OrderBy(submission => submission.SubmittedAt)
            .ToListAsync();
    }

    private IQueryable<Submission> WithDetails()
    {
        return DbSet
            .Include(submission => submission.Task.Milestone.Project.Team)
            .Include(submission => submission.Task.Milestone.Tasks)
            .Include(submission => submission.Task.Assignee.Application.Student.User)
            .Include(submission => submission.Items)
            .Include(submission => submission.Review!.Mentor.User)
            .AsSplitQuery();
    }
}
