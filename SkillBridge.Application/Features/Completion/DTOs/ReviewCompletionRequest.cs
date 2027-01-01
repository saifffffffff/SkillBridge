namespace SkillBridge.Application.Features.Completion.DTOs;

/// <summary>Confirmed = false returns the project to the mentor with a comment.</summary>
public record ReviewCompletionRequest(bool? Confirmed, string? Comment);
