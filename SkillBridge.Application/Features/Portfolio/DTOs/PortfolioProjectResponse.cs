using SkillBridge.Application.Features.Skills.DTOs;
using SkillBridge.Application.Features.Submissions.DTOs;

namespace SkillBridge.Application.Features.Portfolio.DTOs;

/// <summary>A project the student worked on, with its approved milestones.</summary>
public record PortfolioProjectResponse(
    int ProjectId,
    string Title,
    string OrganizationName,
    string RoleTitle,
    bool IsCompleted,
    DateTime? CompletedAt,
    string? FinalEvaluation,
    List<PortfolioMilestoneResponse> Milestones);

/// <summary>An approved milestone: the skills shown in it, and the student's approved work as the evidence.</summary>
public record PortfolioMilestoneResponse(string Title, List<SkillResponse> Skills, List<PortfolioWorkResponse> Work);

public record PortfolioWorkResponse(string TaskTitle, string MentorFeedback, DateTime ApprovedAt, List<SubmissionItemResponse> Evidence);
