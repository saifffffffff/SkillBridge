using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Projects.DTOs;
using SkillBridge.Application.Features.Skills.DTOs;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Enums;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Application.Features.Projects.Services;

public class ProjectService(
    IProjectRepository projects,
    IBriefReviewRepository briefReviews,
    IApplicationRepository applications,
    ISkillRepository skills,
    INotificationRepository notifications,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<ProjectResponse>> CreateAsync(ProjectRequest request)
    {
        var requiredSkills = await skills.GetByIdsAsync(request.SkillIds);
        if (requiredSkills.Count != request.SkillIds.Distinct().Count())
        {
            return Error.ValueInvalid("SkillIds", "One of the skills does not exist.");
        }

        var project = new Project
        {
            EmployerId = currentUser.UserId,
            CreatedAt = DateTime.UtcNow
        };
        FillFromRequest(project, request, requiredSkills);

        await projects.AddAsync(project);
        await unitOfWork.SaveChangesAsync();

        return await GetByIdAsync(project.Id);
    }

    public async Task<Result<ProjectResponse>> UpdateAsync(int id, ProjectRequest request)
    {
        var project = await projects.GetWithDetailsAsync(id);
        if (project is null)
        {
            return Error.NotFound("Project", id.ToString());
        }

        if (project.EmployerId != currentUser.UserId)
        {
            return Error.Forbidden();
        }

        if (project.Status is ProjectStatus.Rejected or ProjectStatus.Archived or ProjectStatus.Completed || project.Team is not null)
        {
            return Error.BusinessRuleViolation("A rejected, archived, completed or running project cannot be edited.");
        }

        var requiredSkills = await skills.GetByIdsAsync(request.SkillIds);
        if (requiredSkills.Count != request.SkillIds.Distinct().Count())
        {
            return Error.ValueInvalid("SkillIds", "One of the skills does not exist.");
        }

        FillFromRequest(project, request, requiredSkills);
        await unitOfWork.SaveChangesAsync();

        return ToResponse(project);
    }

    public async Task<Result<List<ProjectResponse>>> GetMineAsync()
    {
        var employerId = currentUser.UserId;
        var mine = await projects.GetListAsync(project => project.EmployerId == employerId);

        return mine.Select(ToResponse).ToList();
    }

    /// <summary>Projects a student can apply for now: approved, not expired, and with free places.</summary>
    public async Task<Result<List<ProjectResponse>>> SearchAsync(SearchProjectsRequest request)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var found = await projects.GetListAsync(project =>
            project.Status == ProjectStatus.Published
            && (project.ExpiresAt == null || project.ExpiresAt >= today)
            && project.Applications.Count(application => application.Status == ApplicationStatus.Accepted) < project.Capacity
            && (request.Search == null || project.Title.Contains(request.Search) || project.Description.Contains(request.Search))
            && (request.SkillId == null || project.Skills.Any(skill => skill.Id == request.SkillId))
            && (request.MaxDurationWeeks == null || project.DurationWeeks <= request.MaxDurationWeeks)
            && (request.MaxWeeklyHours == null || project.WeeklyHours == null || project.WeeklyHours <= request.MaxWeeklyHours));

        return found.Select(ToResponse).ToList();
    }

    public async Task<Result<ProjectResponse>> GetByIdAsync(int id)
    {
        var project = await projects.GetWithDetailsAsync(id);
        if (project is null)
        {
            return Error.NotFound("Project", id.ToString());
        }

        // A project that is not published is visible only to its employer, its mentor, coordinators, and students who applied to it.
        var userId = currentUser.UserId;
        var canView = project.Status == ProjectStatus.Published
            || project.EmployerId == userId
            || project.Team?.MentorId == userId
            || currentUser.IsCoordinator
            || await applications.ExistsByAsync(application => application.ProjectId == id && application.StudentId == userId);

        if (!canView)
        {
            return Error.Forbidden();
        }

        return ToResponse(project);
    }

    public async Task<Result<List<ProjectResponse>>> GetPendingAsync()
    {
        var pending = await projects.GetListAsync(project => project.Status == ProjectStatus.PendingReview);

        return pending.Select(ToResponse).ToList();
    }

    public async Task<Result<List<ProjectResponse>>> GetExpiredAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var expired = await projects.GetListAsync(
            project => project.Status == ProjectStatus.Published && project.ExpiresAt < today);

        return expired.Select(ToResponse).ToList();
    }

    public async Task<Result<ProjectResponse>> ReviewAsync(int id, ReviewProjectRequest request)
    {
        var project = await projects.GetWithDetailsAsync(id);
        if (project is null)
        {
            return Error.NotFound("Project", id.ToString());
        }

        if (project.Status != ProjectStatus.PendingReview)
        {
            return Error.BusinessRuleViolation("This project is not waiting for review.");
        }

        string message;
        switch (request.Decision)
        {
            case BriefDecision.Approved:
                project.Status = ProjectStatus.Published;
                message = $"Your project '{project.Title}' was approved and is now visible to students.";
                break;
            case BriefDecision.Flagged:
                project.Status = ProjectStatus.Returned;
                message = $"Your project '{project.Title}' is incomplete. Read the coordinator's comment, complete it and send it again.";
                break;
            default:
                project.Status = ProjectStatus.Rejected;
                message = $"Your project '{project.Title}' was rejected. Read the coordinator's comment for the reason.";
                break;
        }

        await AddDecisionAsync(project, request.Decision!.Value, request.Comment);
        await notifications.SendAsync(project.EmployerId, message);
        await unitOfWork.SaveChangesAsync();

        return ToResponse(project);
    }

    public async Task<Result<ProjectResponse>> ArchiveAsync(int id)
    {
        var project = await projects.GetWithDetailsAsync(id);
        if (project is null)
        {
            return Error.NotFound("Project", id.ToString());
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (project.Status != ProjectStatus.Published || project.ExpiresAt is null || project.ExpiresAt >= today)
        {
            return Error.BusinessRuleViolation("Only an expired project can be archived.");
        }

        if (project.Team is not null)
        {
            return Error.BusinessRuleViolation("This project still has a running team, so it cannot be archived.");
        }

        project.Status = ProjectStatus.Archived;
        await AddDecisionAsync(project, BriefDecision.Archived, null);
        await unitOfWork.SaveChangesAsync();

        return ToResponse(project);
    }

    public async Task<Result<List<BriefReviewResponse>>> GetReviewsAsync(int id)
    {
        var project = await projects.GetByIdAsync(id);
        if (project is null)
        {
            return Error.NotFound("Project", id.ToString());
        }

        if (project.EmployerId != currentUser.UserId && !currentUser.IsCoordinator)
        {
            return Error.Forbidden();
        }

        var reviews = await briefReviews.GetByProjectIdAsync(id);

        return reviews
            .Select(review => new BriefReviewResponse(review.Decision.ToString(), review.Comment, review.Coordinator.FullName, review.DecidedAt))
            .ToList();
    }

    /// <summary>A new or edited project always waits for a coordinator, so students only see reviewed information.</summary>
    private static void FillFromRequest(Project project, ProjectRequest request, List<Skill> requiredSkills)
    {
        project.Title = request.Title.Trim();
        project.Description = request.Description.Trim();
        project.DurationWeeks = request.DurationWeeks;
        project.Capacity = request.Capacity;
        project.ExpectedOutputs = request.ExpectedOutputs.Trim();
        project.MentorshipCommitment = request.MentorshipCommitment.Trim();
        project.WeeklyHours = request.WeeklyHours;
        project.StartDate = request.StartDate;
        project.ExpiresAt = request.ExpiresAt;
        project.Skills = requiredSkills;
        project.Status = ProjectStatus.PendingReview;
    }

    /// <summary>Keeps who decided and when (FR 39).</summary>
    private async Task AddDecisionAsync(Project project, BriefDecision decision, string? comment)
    {
        await briefReviews.AddAsync(new BriefReview
        {
            ProjectId = project.Id,
            CoordinatorId = currentUser.UserId,
            Decision = decision,
            Comment = comment,
            DecidedAt = DateTime.UtcNow
        });
    }

    private static ProjectResponse ToResponse(Project project)
    {
        return new ProjectResponse(
            project.Id,
            project.Title,
            project.Description,
            project.Employer.Organization.Name,
            project.Skills.Select(SkillResponse.From).ToList(),
            project.DurationWeeks,
            project.Capacity,
            project.ExpectedOutputs,
            project.MentorshipCommitment,
            project.WeeklyHours,
            project.StartDate,
            project.ExpiresAt,
            project.Status.ToString(),
            project.CreatedAt);
    }
}
