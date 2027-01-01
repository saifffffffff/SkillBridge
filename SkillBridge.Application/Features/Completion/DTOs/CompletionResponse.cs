namespace SkillBridge.Application.Features.Completion.DTOs;

/// <summary>Status is empty until the mentor asks for completion, then Requested, Returned or Confirmed.</summary>
public record CompletionResponse(
    int ProjectId,
    string ProjectTitle,
    string? Status,
    string? FinalEvaluation,
    DateTime? RequestedAt,
    string? CoordinatorName,
    string? CoordinatorComment,
    DateTime? CompletedAt);
