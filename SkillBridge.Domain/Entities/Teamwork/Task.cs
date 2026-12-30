using SkillBridge.Domain.Enums;

using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Teamwork;

public class Task
{
    public int Id { get; set; }
    public int MilestoneId { get; set; }
    public int AssigneeId { get; set; }
    public TaskType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string AcceptanceCriteria { get; set; } = string.Empty;
    public DateOnly Deadline { get; set; }
    public global::SkillBridge.Domain.Enums.TaskStatus Status { get; set; }

    public Milestone Milestone { get; set; } = null!;
    public TeamMember Assignee { get; set; } = null!;
    public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
}
