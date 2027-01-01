using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Application.Features.Teams.Services;

/// <summary>Who belongs to a team. Used by the services that work on the team's milestones and deliverables.</summary>
public static class TeamAccess
{
    public static bool IsJoinedMember(Team team, int userId)
    {
        return team.Members.Any(member => member.Application.StudentId == userId && member.Status == MemberStatus.Joined);
    }

    /// <summary>The team's students, its mentor, the employer of the project, and any coordinator.</summary>
    public static bool CanView(Team team, ICurrentUser user)
    {
        return user.IsCoordinator
            || team.MentorId == user.UserId
            || team.Project.EmployerId == user.UserId
            || team.Members.Any(member => member.Application.StudentId == user.UserId && member.Status != MemberStatus.Declined);
    }
}
