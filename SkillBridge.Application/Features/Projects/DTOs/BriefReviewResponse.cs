namespace SkillBridge.Application.Features.Projects.DTOs;

public record BriefReviewResponse(string Decision, string? Comment, string CoordinatorName, DateTime DecidedAt);
