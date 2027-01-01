namespace SkillBridge.Application.Features.Teams.DTOs;

public record TeamMemberResponse(int Id, string StudentName, string RoleTitle, string Status);

public record TeamResponse(
    int Id,
    int ProjectId,
    string ProjectTitle,
    int? MentorId,
    string? MentorName,
    string? SharedDeliverables,
    List<TeamMemberResponse> Members);
