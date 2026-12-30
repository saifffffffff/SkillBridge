using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Accounts;

public class OrganizationMember
{
    public int UserId { get; set; }
    public int OrganizationId { get; set; }
    public bool CanEmploy { get; set; }
    public bool CanMentor { get; set; }
    public string? Expertise { get; set; }
    public int MaxTeams { get; set; } = 3;

    public User User { get; set; } = null!;
    public Organization Organization { get; set; } = null!;
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<Team> MentoredTeams { get; set; } = new List<Team>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
