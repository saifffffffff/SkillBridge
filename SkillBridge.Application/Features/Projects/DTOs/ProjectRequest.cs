namespace SkillBridge.Application.Features.Projects.DTOs;

/// <summary>The standard project brief form (FR 6), used to create and to edit a project.</summary>
public record ProjectRequest(
    string Title,
    string Description,
    List<int> SkillIds,
    int DurationWeeks,
    int Capacity,
    string ExpectedOutputs,
    string MentorshipCommitment,
    int? WeeklyHours,
    DateOnly? StartDate,
    DateOnly? ExpiresAt);
