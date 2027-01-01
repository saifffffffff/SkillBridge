using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Teams.DTOs;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Enums;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Application.Features.Teams.Services;

public class TeamService(
    ITeamRepository teams,
    IProjectRepository projects,
    IApplicationRepository applications,
    IOrganizationMemberRepository organizationMembers,
    INotificationRepository notifications,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork)
{
    /// <summary>The accepted students who are not in the team yet.</summary>
    public async Task<Result<List<AcceptedStudentResponse>>> GetAcceptedStudentsAsync(int projectId)
    {
        var accepted = await applications.GetListAsync(application =>
            application.ProjectId == projectId
            && application.Status == ApplicationStatus.Accepted
            && application.TeamMember == null);

        return accepted
            .Select(application => new AcceptedStudentResponse(application.Id, application.Student.User.FullName, application.Student.Major))
            .ToList();
    }

    public async Task<Result<List<MentorResponse>>> GetMentorsAsync()
    {
        var mentors = await organizationMembers.GetMentorsAsync();

        return mentors
            .Select(mentor => new MentorResponse(mentor.UserId, mentor.User.FullName, mentor.Expertise, CountCurrentTeams(mentor), mentor.MaxTeams))
            .ToList();
    }

    public async Task<Result<TeamResponse>> CreateAsync(int projectId, CreateTeamRequest request)
    {
        var project = await projects.GetWithDetailsAsync(projectId);
        if (project is null)
        {
            return Error.NotFound("Project", projectId.ToString());
        }

        // An archived project was approved before it expired, so its accepted students can still start.
        if (project.Status is not (ProjectStatus.Published or ProjectStatus.Archived))
        {
            return Error.BusinessRuleViolation("The project is not approved.");
        }

        if (project.Team is not null)
        {
            return new Error(ErrorType.Conflict, "TEAM_EXISTS", "This project already has a team.");
        }

        if (request.Members.Count > project.Capacity)
        {
            return Error.BusinessRuleViolation("The team cannot be bigger than the project's capacity.");
        }

        var team = new Team
        {
            Project = project,
            FormedById = currentUser.UserId,
            SharedDeliverables = request.SharedDeliverables?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        foreach (var member in request.Members)
        {
            var error = await AddMemberToTeamAsync(team, member);
            if (error is not null)
            {
                return error;
            }
        }

        if (request.MentorId is not null)
        {
            var error = await SetMentorAsync(team, request.MentorId.Value);
            if (error is not null)
            {
                return error;
            }
        }

        await teams.AddAsync(team);
        await unitOfWork.SaveChangesAsync();

        return ToResponse(team);
    }

    public async Task<Result<TeamResponse>> AddMemberAsync(int projectId, TeamMemberRequest request)
    {
        var team = await teams.GetByProjectIdAsync(projectId);
        if (team is null)
        {
            return Error.NotFound("Team of project", projectId.ToString());
        }

        if (team.Project.Status == ProjectStatus.Completed)
        {
            return Error.BusinessRuleViolation("The project is completed.");
        }

        if (team.Members.Count(member => member.Status != MemberStatus.Declined) >= team.Project.Capacity)
        {
            return Error.BusinessRuleViolation("The team cannot be bigger than the project's capacity.");
        }

        var error = await AddMemberToTeamAsync(team, request);
        if (error is not null)
        {
            return error;
        }

        await unitOfWork.SaveChangesAsync();

        return ToResponse(team);
    }

    public async Task<Result<TeamResponse>> ChangeRoleAsync(int projectId, int memberId, ChangeRoleRequest request)
    {
        var team = await teams.GetByProjectIdAsync(projectId);
        var member = team?.Members.FirstOrDefault(item => item.Id == memberId);
        if (team is null || member is null)
        {
            return Error.NotFound("Team member", memberId.ToString());
        }

        member.RoleTitle = request.RoleTitle.Trim();
        await unitOfWork.SaveChangesAsync();

        return ToResponse(team);
    }

    public async Task<Result<TeamResponse>> AssignMentorAsync(int projectId, AssignMentorRequest request)
    {
        var team = await teams.GetByProjectIdAsync(projectId);
        if (team is null)
        {
            return Error.NotFound("Team of project", projectId.ToString());
        }

        if (team.Project.Status == ProjectStatus.Completed)
        {
            return Error.BusinessRuleViolation("The project is completed.");
        }

        if (team.MentorId == request.MentorId)
        {
            return ToResponse(team);
        }

        var error = await SetMentorAsync(team, request.MentorId);
        if (error is not null)
        {
            return error;
        }

        await unitOfWork.SaveChangesAsync();

        return ToResponse(team);
    }

    public async Task<Result<TeamResponse>> GetAsync(int projectId)
    {
        var team = await teams.GetByProjectIdAsync(projectId);
        if (team is null)
        {
            return new Error(ErrorType.NotFound, "TEAM_NOT_FORMED", "The team is not formed yet. Please wait for the coordinator.");
        }

        if (!TeamAccess.CanView(team, currentUser))
        {
            return Error.Forbidden();
        }

        return ToResponse(team);
    }

    /// <summary>The teams of the logged-in student or mentor.</summary>
    public async Task<Result<List<TeamResponse>>> GetMineAsync()
    {
        var userId = currentUser.UserId;
        var mine = await teams.GetListAsync(team =>
            team.MentorId == userId
            || team.Members.Any(member => member.Application.StudentId == userId && member.Status != MemberStatus.Declined));

        return mine.Select(ToResponse).ToList();
    }

    public async Task<Result<TeamResponse>> JoinAsync(int projectId)
    {
        var team = await teams.GetByProjectIdAsync(projectId);
        var member = team?.Members.FirstOrDefault(item => item.Application.StudentId == currentUser.UserId && item.Status == MemberStatus.Invited);
        if (team is null || member is null)
        {
            return Error.NotFound("Invitation to project", projectId.ToString());
        }

        member.Status = MemberStatus.Joined;
        member.JoinedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync();

        return ToResponse(team);
    }

    /// <summary>The student refuses the place: it becomes free again and the coordinator is informed.</summary>
    public async Task<Result<TeamResponse>> DeclineAsync(int projectId)
    {
        var team = await teams.GetByProjectIdAsync(projectId);
        var member = team?.Members.FirstOrDefault(item => item.Application.StudentId == currentUser.UserId && item.Status == MemberStatus.Invited);
        if (team is null || member is null)
        {
            return Error.NotFound("Invitation to project", projectId.ToString());
        }

        member.Status = MemberStatus.Declined;

        // The application is no longer Accepted, so it does not count in the project's capacity.
        member.Application.Status = ApplicationStatus.Withdrawn;
        member.Application.StatusChanges.Add(new ApplicationStatusChange
        {
            NewStatus = ApplicationStatus.Withdrawn,
            Note = "The student refused the place in the team.",
            ChangedById = currentUser.UserId,
            ChangedAt = DateTime.UtcNow
        });

        await notifications.SendAsync(
            team.FormedById,
            $"{member.Application.Student.User.FullName} refused the place in the team of '{team.Project.Title}'.");
        await unitOfWork.SaveChangesAsync();

        return ToResponse(team);
    }

    /// <summary>Returns an error when the student was not accepted in this project or is already in the team.</summary>
    private async Task<Error?> AddMemberToTeamAsync(Team team, TeamMemberRequest request)
    {
        var application = await applications.GetWithDetailsAsync(request.ApplicationId);
        if (application is null || application.ProjectId != team.Project.Id || application.Status != ApplicationStatus.Accepted)
        {
            return Error.BusinessRuleViolation($"Application {request.ApplicationId} is not an accepted application of this project.");
        }

        if (team.Members.Any(member => member.Application.Id == application.Id))
        {
            return Error.BusinessRuleViolation($"{application.Student.User.FullName} is already in the team.");
        }

        team.Members.Add(new TeamMember { Application = application, RoleTitle = request.RoleTitle.Trim() });
        await notifications.SendAsync(
            application.StudentId,
            $"You were added to the team of '{team.Project.Title}'. Please confirm joining.");

        return null;
    }

    /// <summary>Returns an error when the mentor does not exist or already has the maximum number of teams.</summary>
    private async Task<Error?> SetMentorAsync(Team team, int mentorId)
    {
        var mentors = await organizationMembers.GetMentorsAsync();
        var mentor = mentors.FirstOrDefault(item => item.UserId == mentorId);
        if (mentor is null)
        {
            return Error.NotFound("Mentor", mentorId.ToString());
        }

        if (CountCurrentTeams(mentor) >= mentor.MaxTeams)
        {
            return Error.BusinessRuleViolation($"{mentor.User.FullName} already has the maximum number of teams.");
        }

        team.Mentor = mentor;
        await notifications.SendAsync(mentor.UserId, $"You are now the mentor of the team of '{team.Project.Title}'.");

        return null;
    }

    private static int CountCurrentTeams(OrganizationMember mentor)
    {
        return mentor.MentoredTeams.Count(team => team.Project.Status != ProjectStatus.Completed);
    }

    private static TeamResponse ToResponse(Team team)
    {
        return new TeamResponse(
            team.Id,
            team.ProjectId,
            team.Project.Title,
            team.Mentor?.User.FullName,
            team.SharedDeliverables,
            team.Members
                .Select(member => new TeamMemberResponse(member.Id, member.Application.Student.User.FullName, member.RoleTitle, member.Status.ToString()))
                .ToList());
    }
}
