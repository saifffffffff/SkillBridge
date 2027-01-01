using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Applications.DTOs;
using SkillBridge.Application.Features.Students.DTOs;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Enums;
using SkillBridge.Domain.Primitives;
using ApplicationEntity = SkillBridge.Domain.Entities.Opportunities.Application;
using Team = SkillBridge.Domain.Entities.Teamwork.Team;
using TeamMember = SkillBridge.Domain.Entities.Teamwork.TeamMember;

namespace SkillBridge.Application.Features.Applications.Services;

public class ApplicationService(
    IApplicationRepository applications,
    IProjectRepository projects,
    IStudentRepository students,
    ITeamRepository teams,
    INotificationRepository notifications,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<MatchResponse>> GetMatchAsync(int projectId)
    {
        var project = await projects.GetWithDetailsAsync(projectId);
        if (project is null || project.Status != ProjectStatus.Published)
        {
            return Error.NotFound("Project", projectId.ToString());
        }

        var student = await students.GetWithProfileAsync(currentUser.UserId);

        return MatchCalculator.Calculate(project, student!);
    }

    public async Task<Result<ApplicationResponse>> ApplyAsync(int projectId)
    {
        var studentId = currentUser.UserId;

        var project = await projects.GetWithDetailsAsync(projectId);
        if (project is null)
        {
            return Error.NotFound("Project", projectId.ToString());
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (project.Status != ProjectStatus.Published || project.ExpiresAt < today)
        {
            return Error.BusinessRuleViolation("This project is not open for applications.");
        }

        if (await applications.ExistsByAsync(item => item.ProjectId == projectId && item.StudentId == studentId))
        {
            return new Error(ErrorType.Conflict, "ALREADY_APPLIED", "You already applied to this project.");
        }

        if (await applications.CountAcceptedAsync(projectId) >= project.Capacity)
        {
            return Error.BusinessRuleViolation("This project has no free places.");
        }

        var student = await students.GetWithProfileAsync(studentId);
        var match = MatchCalculator.Calculate(project, student!);

        var application = new ApplicationEntity
        {
            ProjectId = projectId,
            StudentId = studentId,
            IsEligible = match.IsEligible,
            SubmittedAt = DateTime.UtcNow
        };
        ChangeStatus(application, ApplicationStatus.Submitted, null);

        await applications.AddAsync(application);
        await notifications.SendAsync(project.EmployerId, $"{student!.User.FullName} applied to your project '{project.Title}'.");
        await unitOfWork.SaveChangesAsync();

        return await GetByIdAsync(application.Id);
    }

    public async Task<Result<List<ApplicationResponse>>> GetMineAsync()
    {
        var studentId = currentUser.UserId;
        var mine = await applications.GetListAsync(application => application.StudentId == studentId);

        return mine.Select(ToResponse).ToList();
    }

    public async Task<Result<List<ApplicationResponse>>> GetAllAsync()
    {
        var all = await applications.GetListAsync(application => true);

        return all.Select(ToResponse).ToList();
    }

    public async Task<Result<ApplicationResponse>> GetByIdAsync(int id)
    {
        var application = await applications.GetWithDetailsAsync(id);
        if (application is null)
        {
            return Error.NotFound("Application", id.ToString());
        }

        var userId = currentUser.UserId;
        if (application.StudentId != userId
            && application.Project.EmployerId != userId
            && !currentUser.IsCoordinator)
        {
            return Error.Forbidden();
        }

        return ToResponse(application);
    }

    /// <summary>The applicants of one of the employer's projects. skillId keeps only the applicants who have that skill.</summary>
    public async Task<Result<List<ApplicantResponse>>> GetApplicantsAsync(int projectId, int? skillId)
    {
        var project = await projects.GetByIdAsync(projectId);
        if (project is null)
        {
            return Error.NotFound("Project", projectId.ToString());
        }

        if (project.EmployerId != currentUser.UserId)
        {
            return Error.Forbidden();
        }

        var applicants = await applications.GetListAsync(application =>
            application.ProjectId == projectId
            && (skillId == null || application.Student.StudentSkills.Any(studentSkill => studentSkill.SkillId == skillId)));

        return applicants
            .Select(application => new ApplicantResponse(
                application.Id,
                application.Status.ToString(),
                application.SubmittedAt,
                application.Student.User.FullName,
                application.Student.Major,
                application.Student.Interests,
                application.Student.StudentSkills.Select(StudentSkillResponse.From).ToList(),
                application.Student.PriorProjects.Select(PriorProjectResponse.From).ToList(),
                MatchCalculator.Calculate(application.Project, application.Student)))
            .ToList();
    }

    public async Task<Result<ApplicationResponse>> UpdateStatusAsync(int id, UpdateApplicationStatusRequest request)
    {
        var application = await applications.GetWithDetailsAsync(id);
        if (application is null)
        {
            return Error.NotFound("Application", id.ToString());
        }

        if (application.Project.EmployerId != currentUser.UserId)
        {
            return Error.Forbidden();
        }

        if (application.Status is ApplicationStatus.Accepted or ApplicationStatus.Rejected or ApplicationStatus.Withdrawn)
        {
            return Error.BusinessRuleViolation("This application already has a final decision.");
        }

        // The enum is written in the order of the steps, so a smaller value means going back.
        var newStatus = request.Status!.Value;
        if (newStatus <= application.Status)
        {
            return Error.BusinessRuleViolation($"The application is already {application.Status}.");
        }
        
        // student can be eligible - choice returns to the employer 

        //if (newStatus == ApplicationStatus.Shortlisted)
        //{
        //    var match = MatchCalculator.Calculate(application.Project, application.Student);
        //    if (!match.IsEligible)
        //    {
        //        return Error.BusinessRuleViolation($"The student is not eligible. {string.Join(" ", match.Reasons)}");
        //    }
        //}

        if (newStatus == ApplicationStatus.Accepted)
        {
            if (application.Status != ApplicationStatus.Shortlisted)
            {
                return Error.BusinessRuleViolation("Shortlist the student before accepting.");
            }

            if (await applications.CountAcceptedAsync(application.ProjectId) >= application.Project.Capacity)
            {
                return Error.BusinessRuleViolation("The number of accepted students cannot be more than the project's capacity.");
            }
        }

        if (newStatus == ApplicationStatus.Accepted)
        {
            await AddToTeamAsync(application);
        }

        ChangeStatus(application, newStatus, request.Note);
        await notifications.SendAsync(application.StudentId, $"Your application to '{application.Project.Title}' is now: {newStatus}.");
        await unitOfWork.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    /// <summary>An accepted student goes into the project's team directly; the mentor assigns the role later.</summary>
    private async Task AddToTeamAsync(ApplicationEntity application)
    {
        var team = await teams.GetByProjectIdAsync(application.ProjectId);
        if (team is null)
        {
            team = new Team
            {
                ProjectId = application.ProjectId,
                Project = application.Project,
                FormedById = currentUser.UserId,
                CreatedAt = DateTime.UtcNow
            };
            await teams.AddAsync(team);
        }

        if (team.Members.Any(member => member.Application.Id == application.Id))
        {
            return;
        }

        team.Members.Add(new TeamMember
        {
            Application = application,
            RoleTitle = "Unassigned",
            Status = MemberStatus.Invited
        });
        await notifications.SendAsync(
            application.StudentId,
            $"You were added to the team of '{application.Project.Title}'. Please confirm joining.");
    }

    /// <summary>Changes the status and keeps who changed it and when (FR 39).</summary>
    private void ChangeStatus(ApplicationEntity application, ApplicationStatus newStatus, string? note)
    {
        application.Status = newStatus;
        application.StatusChanges.Add(new ApplicationStatusChange
        {
            NewStatus = newStatus,
            Note = note,
            ChangedById = currentUser.UserId,
            ChangedAt = DateTime.UtcNow
        });
    }

    private static ApplicationResponse ToResponse(ApplicationEntity application)
    {
        return new ApplicationResponse(
            application.Id,
            application.ProjectId,
            application.Project.Title,
            application.Project.Employer.Organization.Name,
            application.Student.User.FullName,
            application.Status.ToString(),
            application.IsEligible,
            application.SubmittedAt,
            application.StatusChanges
                .OrderBy(change => change.ChangedAt)
                .Select(change => new StatusChangeResponse(change.NewStatus.ToString(), change.Note, change.ChangedBy.FullName, change.ChangedAt))
                .ToList());
    }
}
