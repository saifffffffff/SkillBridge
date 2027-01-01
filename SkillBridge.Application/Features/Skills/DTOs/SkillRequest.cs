namespace SkillBridge.Application.Features.Skills.DTOs;

/// <summary>Used by a coordinator to add or edit a skill.</summary>
public record SkillRequest(string Name, string? Category);
