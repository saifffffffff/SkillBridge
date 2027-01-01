using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Application.Features.Submissions.DTOs;

/// <summary>Url is the shared link, or the address that downloads the uploaded file.</summary>
public record SubmissionItemResponse(int Id, string Type, string Url, string? FileName)
{
    public static SubmissionItemResponse From(SubmissionItem item) => new(
        item.Id,
        item.Type.ToString(),
        item.Type == ItemType.Link ? item.Url : $"/api/submissions/items/{item.Id}/file",
        item.FileName);
}

public record SubmissionReviewResponse(string Decision, string Feedback, string MentorName, DateTime ReviewedAt);

public record SubmissionResponse(
    int Id,
    int TaskId,
    string TaskTitle,
    string AcceptanceCriteria,
    string StudentName,
    int VersionNo,
    string? ProgressNote,
    bool IsLate,
    DateTime? SubmittedAt,
    List<SubmissionItemResponse> Items,
    SubmissionReviewResponse? Review);
