using SkillBridge.Domain.Enums;

using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Delivery;

public class Review
{
    public int Id { get; set; }
    public int SubmissionId { get; set; }
    public int MentorId { get; set; }
    public ReviewDecision Decision { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public DateTime ReviewedAt { get; set; }

    public Submission Submission { get; set; } = null!;
    public OrganizationMember Mentor { get; set; } = null!;
}
