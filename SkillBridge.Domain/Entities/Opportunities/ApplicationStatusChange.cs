using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Enums;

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
