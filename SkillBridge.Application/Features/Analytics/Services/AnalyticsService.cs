using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Features.Analytics.DTOs;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Enums;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Application.Features.Analytics.Services;

/// <summary>The coordinator dashboard. Nothing here is saved: every number is counted from the existing data.</summary>
public class AnalyticsService(IProjectRepository projects, IOrganizationMemberRepository organizationMembers)
{
    public async Task<Result<AnalyticsResponse>> GetAsync()
    {
        var approved = await projects.GetApprovedWithProgressAsync();
        var mentors = await organizationMembers.GetMentorsAsync();

        var started = approved.Where(project => project.Team is not null).ToList();
        var completed = started.Count(project => project.Status == ProjectStatus.Completed);
        var students = started
            .SelectMany(project => JoinedMembers(project))
            .Select(member => member.Application.StudentId)
            .Distinct()
            .Count();

        return new AnalyticsResponse(
            students,
            started.Count,
            completed,
            started.Count == 0 ? 0 : Math.Round(100.0 * completed / started.Count, 1),
            approved.Sum(CountOverdueMilestones),
            AverageReviewHours(approved.SelectMany(GetSubmissions)),
            mentors.Select(mentor => ToWorkload(mentor, started)).ToList(),
            approved.Select(ToProgress).ToList());
    }

    private static MentorWorkloadResponse ToWorkload(OrganizationMember mentor, List<Project> started)
    {
        var mentored = started.Where(project => project.Team!.MentorId == mentor.UserId).ToList();
        var reviewed = started.SelectMany(GetSubmissions).Where(submission => submission.Review?.MentorId == mentor.UserId);

        return new MentorWorkloadResponse(
            mentor.UserId,
            mentor.User.FullName,
            mentored.Count(project => project.Status != ProjectStatus.Completed),
            mentor.MaxTeams,
            mentored.SelectMany(GetSubmissions).Count(submission => submission.Review is null),
            AverageReviewHours(reviewed));
    }

    private static ProjectProgressResponse ToProgress(Project project)
    {
        return new ProjectProgressResponse(
            project.Id,
            project.Title,
            project.Employer.Organization.Name,
            project.Status.ToString(),
            project.CompletionStatus?.ToString(),
            JoinedMembers(project).Count(),
            project.Milestones.Count,
            project.Milestones.Count(milestone => milestone.Status == MilestoneStatus.Approved),
            CountOverdueMilestones(project));
    }

    private static IEnumerable<TeamMember> JoinedMembers(Project project)
    {
        return project.Team?.Members.Where(member => member.Status == MemberStatus.Joined) ?? [];
    }

    private static IEnumerable<Submission> GetSubmissions(Project project)
    {
        return project.Milestones.SelectMany(milestone => milestone.Tasks).SelectMany(task => task.Submissions);
    }

    private static int CountOverdueMilestones(Project project)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return project.Milestones.Count(milestone => milestone.Status != MilestoneStatus.Approved && milestone.DueDate < today);
    }

    /// <summary>The average time between submitting the work and the mentor's review.</summary>
    private static double? AverageReviewHours(IEnumerable<Submission> submissions)
    {
        var hours = submissions
            .Where(submission => submission.Review is not null)
            .Select(submission => (submission.Review!.ReviewedAt - submission.SubmittedAt!.Value).TotalHours)
            .ToList();

        return hours.Count == 0 ? null : Math.Round(hours.Average(), 1);
    }
}
