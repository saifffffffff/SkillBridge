using SkillBridge.Domain.Enums;

using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Teamwork;

public class TeamMember
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public int ApplicationId { get; set; }
    public string RoleTitle { get; set; } = string.Empty;
    public MemberStatus Status { get; set; }
    public DateTime? JoinedAt { get; set; }

    public Team Team { get; set; } = null!;
    public Application Application { get; set; } = null!;
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
    public ICollection<Skill> CompletionSkills { get; set; } = new List<Skill>();
}
