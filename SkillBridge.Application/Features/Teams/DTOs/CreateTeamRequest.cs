namespace SkillBridge.Application.Features.Teams.DTOs;

/// <summary>MentorId can be empty: the team then waits until a mentor is free.</summary>
public record CreateTeamRequest(List<TeamMemberRequest> Members, int? MentorId, string? SharedDeliverables);

public record TeamMemberRequest(int ApplicationId, string RoleTitle);
