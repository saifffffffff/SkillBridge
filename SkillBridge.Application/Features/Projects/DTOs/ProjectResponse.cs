using SkillBridge.Application.Features.Skills.DTOs;

namespace SkillBridge.Application.Features.Projects.DTOs;

public record ProjectResponse(
    int Id,
    string Title,
    string Description,
    string OrganizationName,
    List<SkillResponse> Skills,
    int DurationWeeks,
    int Capacity,
    string ExpectedOutputs,
    string MentorshipCommitment,
    int? WeeklyHours,
    DateOnly? StartDate,
    DateOnly? ExpiresAt,
    string Status,
    DateTime CreatedAt);
