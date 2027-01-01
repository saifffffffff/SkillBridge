namespace SkillBridge.Application.Features.Submissions.DTOs;

/// <summary>Sent as a form, together with an optional file. A link or a file is needed.</summary>
public record SubmitWorkRequest(string? Link, string? ProgressNote);
