using SkillBridge.Domain.Enums;

using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Opportunities;

public class Project
{
    public int Id { get; set; }
    public int EmployerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationWeeks { get; set; }
    public int Capacity { get; set; }
    public string ExpectedOutputs { get; set; } = string.Empty;
    public int? WeeklyHours { get; set; }
    public string MentorshipCommitment { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; }
    public DateOnly? ExpiresAt { get; set; }
    public string? FinalEvaluation { get; set; }
    public CompletionStatus? CompletionStatus { get; set; }
    public DateTime? CompletionRequestedAt { get; set; }
    public int? CompletionCoordinatorId { get; set; }
    public string? CoordinatorComment { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public OrganizationMember Employer { get; set; } = null!;
    public User? CompletionCoordinator { get; set; }
    public ICollection<Skill> Skills { get; set; } = new List<Skill>();
    public ICollection<BriefReview> BriefReviews { get; set; } = new List<BriefReview>();
    public ICollection<Application> Applications { get; set; } = new List<Application>();
    public Team? Team { get; set; }
    public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
}
