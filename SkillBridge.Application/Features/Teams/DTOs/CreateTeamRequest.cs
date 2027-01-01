namespace SkillBridge.Application.Features.Teams.DTOs;

/// <summary>The coordinator only picks the accepted students; the mentor assigns roles and deliverables later.</summary>
public record CreateTeamRequest(List<TeamMemberRequest> Members);

public record TeamMemberRequest(int ApplicationId);
