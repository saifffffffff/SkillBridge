using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Milestones.DTOs;
using SkillBridge.Application.Features.Skills.DTOs;
using SkillBridge.Application.Features.Teams.Services;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Enums;
using SkillBridge.Domain.Primitives;
using TaskEntity = SkillBridge.Domain.Entities.Teamwork.Task;

namespace SkillBridge.Application.Features.Milestones.Services;

/// <summary>
/// The team plans a milestone (Pending), the mentor confirms it (InProgress),
/// and it becomes Approved when all its tasks are done.
/// </summary>
public class MilestoneService(
    IMilestoneRepository milestones,
    ITeamRepository teams,
    ITaskRepository tasks,
    ISkillRepository skills,
    INotificationRepository notifications,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<List<MilestoneResponse>>> GetByProjectAsync(int projectId)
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

        var plan = await milestones.GetByProjectIdAsync(projectId);

        return plan.Select(ToResponse).ToList();
    }

    public async Task<Result<MilestoneResponse>> CreateAsync(int projectId, MilestoneRequest request)
    {
        var team = await teams.GetByProjectIdAsync(projectId);
        if (team is null)
        {
            return Error.NotFound("Team of project", projectId.ToString());
        }

        var error = CheckPlan(team, request);
        if (error is not null)
        {
            return error;
        }

        var milestone = new Milestone { ProjectId = projectId };
        FillFromRequest(milestone, request, team);

        await milestones.AddAsync(milestone);
        await unitOfWork.SaveChangesAsync();

        return ToResponse(milestone);
    }

    public async Task<Result<MilestoneResponse>> UpdateAsync(int id, MilestoneRequest request)
    {
        var milestone = await milestones.GetWithDetailsAsync(id);
        if (milestone is null)
        {
            return Error.NotFound("Milestone", id.ToString());
        }

        var team = (await teams.GetByProjectIdAsync(milestone.ProjectId))!;
        var error = CheckPlan(team, request);
        if (error is not null)
        {
            return error;
        }

        if (milestone.Status != MilestoneStatus.Pending)
        {
            return Error.BusinessRuleViolation("The mentor already confirmed this milestone, so it cannot be edited.");
        }

        FillFromRequest(milestone, request, team);
        await unitOfWork.SaveChangesAsync();

        return ToResponse(milestone);
    }

    public async Task<Result<MilestoneResponse>> ReviewPlanAsync(int id, ReviewPlanRequest request)
    {
        var milestone = await milestones.GetWithDetailsAsync(id);
        if (milestone is null)
        {
            return Error.NotFound("Milestone", id.ToString());
        }

        var team = (await teams.GetByProjectIdAsync(milestone.ProjectId))!;
        if (team.MentorId != currentUser.UserId)
        {
            return Error.Forbidden();
        }

        if (milestone.Status != MilestoneStatus.Pending)
        {
            return Error.BusinessRuleViolation("This milestone is already confirmed.");
        }

        string message;
        if (request.Confirmed!.Value)
        {
            milestone.Status = MilestoneStatus.InProgress;
            message = $"The mentor confirmed the milestone '{milestone.Title}'.";
        }
        else
        {
            message = $"The mentor asked for changes in the milestone '{milestone.Title}': {request.Comment}";
        }

        foreach (var member in team.Members.Where(member => member.Status == MemberStatus.Joined))
        {
            await notifications.SendAsync(member.Application.StudentId, message);
        }

        await unitOfWork.SaveChangesAsync();

        return ToResponse(milestone);
    }

    /// <summary>Links a completed milestone to the skills the students demonstrated in it (FR 31).</summary>
    public async Task<Result<MilestoneResponse>> SetSkillsAsync(int id, MilestoneSkillsRequest request)
    {
        var milestone = await milestones.GetWithDetailsAsync(id);
        if (milestone is null)
        {
            return Error.NotFound("Milestone", id.ToString());
        }

        var team = (await teams.GetByProjectIdAsync(milestone.ProjectId))!;
        if (team.MentorId != currentUser.UserId && !currentUser.IsCoordinator)
        {
            return Error.Forbidden();
        }

        if (milestone.Status != MilestoneStatus.Approved)
        {
            return Error.BusinessRuleViolation("Skills can be linked only to a completed milestone.");
        }

        var demonstratedSkills = await skills.GetByIdsAsync(request.SkillIds);
        if (demonstratedSkills.Count != request.SkillIds.Distinct().Count())
        {
            return Error.ValueInvalid("SkillIds", "One of the skills does not exist.");
        }

        milestone.Skills = demonstratedSkills;
        await unitOfWork.SaveChangesAsync();

        return ToResponse(milestone);
    }

    public async Task<Result<List<MyTaskResponse>>> GetMyTasksAsync()
    {
        var mine = await tasks.GetByStudentIdAsync(currentUser.UserId);

        return mine
            .Select(task => new MyTaskResponse(
                task.Id,
                task.Title,
                task.AcceptanceCriteria,
                task.Deadline,
                task.Status.ToString(),
                task.Milestone.Title,
                task.Milestone.Status.ToString(),
                task.Milestone.ProjectId,
                task.Milestone.Project.Title))
            .ToList();
    }

    private Error? CheckPlan(Team team, MilestoneRequest request)
    {
        if (!TeamAccess.IsJoinedMember(team, currentUser.UserId) && team.MentorId != currentUser.UserId)
        {
            return Error.Forbidden();
        }

        if (team.MentorId is null)
        {
            return Error.BusinessRuleViolation("The team has no mentor yet.");
        }

        if (team.Project.CompletionStatus is CompletionStatus.Requested or CompletionStatus.Confirmed)
        {
            return Error.BusinessRuleViolation("The project is completed or waiting for completion.");
        }

        var joinedIds = team.Members.Where(member => member.Status == MemberStatus.Joined).Select(member => member.Id).ToList();
        if (request.Tasks.Any(task => !joinedIds.Contains(task.AssigneeId)))
        {
            return Error.BusinessRuleViolation("Every task must be assigned to a student who joined the team.");
        }

        var projectEnd = team.Project.StartDate?.AddDays(team.Project.DurationWeeks * 7);
        if (request.DueDate > projectEnd || request.Tasks.Any(task => task.Deadline > projectEnd))
        {
            return Error.BusinessRuleViolation($"A deadline cannot be after the end of the project ({projectEnd:yyyy-MM-dd}).");
        }

        return null;
    }

    private static void FillFromRequest(Milestone milestone, MilestoneRequest request, Team team)
    {
        milestone.Title = request.Title.Trim();
        milestone.Description = request.Description?.Trim();
        milestone.DueDate = request.DueDate;
        milestone.Tasks = request.Tasks
            .Select(task => new TaskEntity
            {
                Title = task.Title.Trim(),
                Assignee = team.Members.First(member => member.Id == task.AssigneeId),
                AcceptanceCriteria = task.AcceptanceCriteria.Trim(),
                Deadline = task.Deadline
            })
            .ToList();
    }

    private static MilestoneResponse ToResponse(Milestone milestone)
    {
        return new MilestoneResponse(
            milestone.Id,
            milestone.ProjectId,
            milestone.Title,
            milestone.Description,
            milestone.DueDate,
            milestone.Status.ToString(),
            milestone.Tasks
                .Select(task => new TaskResponse(
                    task.Id,
                    task.Title,
                    task.Assignee.Application.Student.User.FullName,
                    task.AcceptanceCriteria,
                    task.Deadline,
                    task.Status.ToString()))
                .ToList(),
            milestone.Skills.Select(SkillResponse.From).ToList());
    }
}
