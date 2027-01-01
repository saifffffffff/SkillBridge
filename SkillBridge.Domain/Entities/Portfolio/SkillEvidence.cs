
namespace SkillBridge.Domain.Entities.Portfolio;

public class SkillEvidence
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int SkillId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;

    public StudentSkill StudentSkill { get; set; } = null!;
}
