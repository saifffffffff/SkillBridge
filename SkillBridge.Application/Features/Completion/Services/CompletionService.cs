using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Completion.DTOs;
using SkillBridge.Application.Features.Teams.Services;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Enums;
using SkillBridge.Domain.Primitives;
using TaskStatus = SkillBridge.Domain.Enums.TaskStatus;

namespace SkillBridge.Application.Features.Completion.Services;

/// <summary>The mentor writes the final evaluation and asks for completion, then a coordinator confirms it or returns it.</summary>
public class CompletionService(
    ITeamRepository teams,
    IMilestoneRepository milestones,
    INotificationRepository notifications,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<CompletionResponse>> GetAsync(int projectId)
    {
        var team = await teams.GetByProjectIdAsync(projectId);
        if (team is null)
        {
            return Error.NotFound("Team of project", projectId.ToString());
        }

        if (!TeamAccess.CanView(team, currentUser))
        {
            return Error.Forbidden();
        }

        return ToResponse(team.Project);
    }

    public async Task<Result<CompletionResponse>> RequestAsync(int projectId, CompletionRequest request)
    {
        var team = await teams.GetByProjectIdAsync(projectId);
        if (team is null)
        {
            return Error.NotFound("Team of project", projectId.ToString());
        }

        if (team.MentorId != currentUser.UserId)
        {
            return Error.Forbidden();
        }

        var project = team.Project;
        if (project.CompletionStatus is CompletionStatus.Requested or CompletionStatus.Confirmed)
        {
            return Error.BusinessRuleViolation("The completion of this project was already requested.");
        }

        var plan = await milestones.GetByProjectIdAsync(projectId);
        var hasOpenTasks = plan.Any(milestone => milestone.Tasks.Any(task => task.Status is not (TaskStatus.Done or TaskStatus.Rejected)));
        if (hasOpenTasks || !plan.Any(milestone => milestone.Status == MilestoneStatus.Approved))
        {
            return Error.BusinessRuleViolation("The project needs at least one approved milestone and no open tasks.");
        }

        project.FinalEvaluation = request.FinalEvaluation.Trim();
        project.CompletionStatus = CompletionStatus.Requested;
        project.CompletionRequestedAt = DateTime.UtcNow;

        await notifications.SendAsync(team.FormedById, $"The mentor asked to complete the project '{project.Title}'.");
        await unitOfWork.SaveChangesAsync();

        return ToResponse(project);
    }

    public async Task<Result<CompletionResponse>> ReviewAsync(int projectId, ReviewCompletionRequest request)
    {
        var team = await teams.GetByProjectIdAsync(projectId);
        if (team is null)
        {
            return Error.NotFound("Team of project", projectId.ToString());
        }

        var project = team.Project;
        if (project.CompletionStatus != CompletionStatus.Requested)
        {
            return Error.BusinessRuleViolation("The mentor did not ask to complete this project.");
        }

        project.CompletionCoordinatorId = currentUser.UserId;
        project.CoordinatorComment = request.Comment?.Trim();

        if (request.Confirmed!.Value)
        {
            project.CompletionStatus = CompletionStatus.Confirmed;
            project.CompletedAt = DateTime.UtcNow;
            project.Status = ProjectStatus.Completed;

            var message = $"The project '{project.Title}' is completed.";
            foreach (var member in team.Members.Where(member => member.Status == MemberStatus.Joined))
            {
                await notifications.SendAsync(member.Application.StudentId, message);
            }

            await notifications.SendAsync(team.MentorId!.Value, message);
        }
        else
        {
            project.CompletionStatus = CompletionStatus.Returned;
            await notifications.SendAsync(
                team.MentorId!.Value,
                $"The coordinator returned the completion of '{project.Title}'. Read the coordinator's comment.");
        }

        await unitOfWork.SaveChangesAsync();

        return await GetAsync(projectId);
    }

    private static CompletionResponse ToResponse(Project project)
    {
        return new CompletionResponse(
            project.Id,
            project.Title,
            project.CompletionStatus?.ToString(),
            project.FinalEvaluation,
            project.CompletionRequestedAt,
            project.CompletionCoordinator?.FullName,
            project.CoordinatorComment,
            project.CompletedAt);
    }
}
