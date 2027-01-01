using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Portfolio.DTOs;
using SkillBridge.Application.Features.Skills.DTOs;
using SkillBridge.Application.Features.Submissions.DTOs;
using SkillBridge.Domain.Enums;
using SkillBridge.Domain.Primitives;
using TaskEntity = SkillBridge.Domain.Entities.Teamwork.Task;
using TaskStatus = SkillBridge.Domain.Enums.TaskStatus;

namespace SkillBridge.Application.Features.Portfolio.Services;

public class PortfolioService(ITaskRepository tasks, ICurrentUser currentUser)
{
    /// <summary>The student's approved tasks, grouped by project and then by milestone. Empty when nothing is approved yet.</summary>
    public async Task<Result<List<PortfolioProjectResponse>>> GetMineAsync()
    {
        var mine = await tasks.GetByStudentIdAsync(currentUser.UserId);

        return mine
            .Where(task => task.Status == TaskStatus.Done && task.Milestone.Status == MilestoneStatus.Approved)
            .GroupBy(task => task.Milestone.Project)
            .Select(projectTasks => new PortfolioProjectResponse(
                projectTasks.Key.Id,
                projectTasks.Key.Title,
                projectTasks.Key.Employer.Organization.Name,
                projectTasks.First().Assignee.RoleTitle,
                projectTasks.Key.Status == ProjectStatus.Completed,
                projectTasks.Key.CompletedAt,
                projectTasks.Key.Status == ProjectStatus.Completed ? projectTasks.Key.FinalEvaluation : null,
                projectTasks
                    .GroupBy(task => task.Milestone)
                    .Select(milestoneTasks => new PortfolioMilestoneResponse(
                        milestoneTasks.Key.Title,
                        milestoneTasks.Key.Skills.Select(SkillResponse.From).ToList(),
                        milestoneTasks.Select(ToWork).ToList()))
                    .ToList()))
            .ToList();
    }

    private static PortfolioWorkResponse ToWork(TaskEntity task)
    {
        var approved = task.Submissions.First(submission => submission.Review?.Decision == ReviewDecision.Approved);

        return new PortfolioWorkResponse(
            task.Title,
            approved.Review!.Feedback,
            approved.Review.ReviewedAt,
            approved.Items.Select(SubmissionItemResponse.From).ToList());
    }
}
