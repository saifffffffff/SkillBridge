using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Teamwork;

public class Team
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int? MentorId { get; set; }
    public int FormedById { get; set; }
    public string? SharedDeliverables { get; set; }
    public DateTime CreatedAt { get; set; }

    public Project Project { get; set; } = null!;
    public OrganizationMember? Mentor { get; set; }
    public User FormedBy { get; set; } = null!;
    public ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();
}
