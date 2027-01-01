namespace SkillBridge.Application.Features.Applications.DTOs;

public record StatusChangeResponse(string Status, string? Note, string ChangedBy, DateTime ChangedAt);

public record ApplicationResponse(
    int Id,
    int ProjectId,
    string ProjectTitle,
    string OrganizationName,
    string StudentName,
    string Status,
    bool IsEligible,
    DateTime SubmittedAt,
    List<StatusChangeResponse> History);
