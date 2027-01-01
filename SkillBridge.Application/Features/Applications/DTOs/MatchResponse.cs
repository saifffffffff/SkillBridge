namespace SkillBridge.Application.Features.Applications.DTOs;

/// <summary>The criteria that explain how a student fits a project (FR 38). Reasons says why the student is not eligible.</summary>
public record MatchResponse(
    bool IsEligible,
    List<string> MatchedSkills,
    List<string> MissingSkills,
    int? ProjectWeeklyHours,
    int? StudentWeeklyHours,
    DateOnly? ProjectStartDate,
    DateOnly? ProjectEndDate,
    DateOnly? StudentAvailableFrom,
    DateOnly? StudentAvailableTo,
    List<string> Reasons);
