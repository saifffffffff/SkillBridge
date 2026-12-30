using SkillBridge.Domain.Enums;

using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Opportunities;

public class ApplicationStatusChange
{
    public int Id { get; set; }
    public int ApplicationId { get; set; }
    public int ChangedById { get; set; }
    public ApplicationStatus NewStatus { get; set; }
    public string? Note { get; set; }
    public DateTime ChangedAt { get; set; }

    public Application Application { get; set; } = null!;
    public User ChangedBy { get; set; } = null!;
}
