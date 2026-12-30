using SkillBridge.Domain.Enums;

using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Delivery;

public class SubmissionItem
{
    public int Id { get; set; }
    public int SubmissionId { get; set; }
    public ItemType Type { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? FileName { get; set; }

    public Submission Submission { get; set; } = null!;
}
