using SkillBridge.Domain.Enums;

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
