namespace SkillBridge.Application.Features.Milestones.DTOs;

/// <summary>Confirmed = false means the mentor asks the students to change the plan.</summary>
public record ReviewPlanRequest(bool? Confirmed, string? Comment);
