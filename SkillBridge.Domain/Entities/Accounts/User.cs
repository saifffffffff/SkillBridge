using SkillBridge.Domain.Entities.Notifications;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Domain.Entities.Accounts;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public AccountStatus Status { get; set; }
    public bool IsAdmin { get; set; }
    public DateTime CreatedAt { get; set; }

    public Student? Student { get; set; }
    public OrganizationMember? OrganizationMember { get; set; }
    public ICollection<Project> CoordinatedCompletionProjects { get; set; } = new List<Project>();
    public ICollection<BriefReview> BriefReviews { get; set; } = new List<BriefReview>();
    public ICollection<ApplicationStatusChange> ApplicationStatusChanges { get; set; } = new List<ApplicationStatusChange>();
    public ICollection<Team> FormedTeams { get; set; } = new List<Team>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
