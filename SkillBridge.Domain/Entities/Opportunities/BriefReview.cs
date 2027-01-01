using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Domain.Entities.Opportunities;

public class BriefReview
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int CoordinatorId { get; set; }
    public BriefDecision Decision { get; set; }
    public string? Comment { get; set; }
    public DateTime DecidedAt { get; set; }

    public Project Project { get; set; } = null!;
    public User Coordinator { get; set; } = null!;
}
