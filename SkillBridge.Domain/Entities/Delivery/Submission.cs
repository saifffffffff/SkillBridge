using SkillBridge.Domain.Enums;
using TaskEntity = SkillBridge.Domain.Entities.Teamwork.Task;

using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Delivery;

public class Submission
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public int VersionNo { get; set; }
    public string? ProgressNote { get; set; }
    public SubmissionStatus Status { get; set; }
    public bool IsLate { get; set; }
    public DateTime? SubmittedAt { get; set; }

    public TaskEntity Task { get; set; } = null!;
    public ICollection<SubmissionItem> Items { get; set; } = new List<SubmissionItem>();
    public Review? Review { get; set; }
}
