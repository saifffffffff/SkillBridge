using SkillBridge.Domain.Enums;

using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Opportunities;

public class Application
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int StudentId { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime SubmittedAt { get; set; }

    public Project Project { get; set; } = null!;
    public Student Student { get; set; } = null!;
    public ICollection<ApplicationStatusChange> StatusChanges { get; set; } = new List<ApplicationStatusChange>();
    public TeamMember? TeamMember { get; set; }
}
