using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Enums;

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
