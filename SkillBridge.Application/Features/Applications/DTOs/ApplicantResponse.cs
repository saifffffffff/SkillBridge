using SkillBridge.Application.Features.Students.DTOs;

namespace SkillBridge.Application.Features.Applications.DTOs;

/// <summary>What the employer sees about an applicant. Contact information is left out on purpose.</summary>
public record ApplicantResponse(
    int ApplicationId,
    string Status,
    DateTime SubmittedAt,
    string StudentName,
    string? Major,
    string? Interests,
    List<StudentSkillResponse> Skills,
    List<PriorProjectResponse> PriorProjects,
    MatchResponse Match);
