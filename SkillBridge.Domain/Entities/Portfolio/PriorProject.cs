using SkillBridge.Domain.Entities.Accounts;

namespace SkillBridge.Domain.Entities.Portfolio;

public class PriorProject
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public Student Student { get; set; } = null!;
    public ICollection<Skill> Skills { get; set; } = new List<Skill>();
}
