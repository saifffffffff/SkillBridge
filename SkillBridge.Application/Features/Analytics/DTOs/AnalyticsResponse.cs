namespace SkillBridge.Application.Features.Analytics.DTOs;

/// <summary>
/// CompletionRate is the percentage of completed projects from the projects that have a team.
/// The averages are empty when nothing is reviewed yet.
/// </summary>
public record AnalyticsResponse(
    int ParticipatingStudents,
    int StartedProjects,
    int CompletedProjects,
    double CompletionRate,
    int OverdueMilestones,
    double? AverageReviewHours,
    List<MentorWorkloadResponse> Mentors,
    List<ProjectProgressResponse> Projects);

public record MentorWorkloadResponse(
    int MentorId,
    string FullName,
    int CurrentTeams,
    int MaxTeams,
    int WaitingReviews,
    double? AverageReviewHours);

public record ProjectProgressResponse(
    int ProjectId,
    string Title,
    string OrganizationName,
    string Status,
    string? CompletionStatus,
    int Students,
    int Milestones,
    int ApprovedMilestones,
    int OverdueMilestones);
