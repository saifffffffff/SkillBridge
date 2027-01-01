namespace SkillBridge.Application.Features.Projects.DTOs;

public record SearchProjectsRequest(
    string? Search,
    int? SkillId,
    int? MaxDurationWeeks,
    int? MaxWeeklyHours);
