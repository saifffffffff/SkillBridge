using SkillBridge.Domain.Enums;

using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Portfolio;

public class StudentSkill
{
    public int StudentId { get; set; }
    public int SkillId { get; set; }
    public SkillLevel Level { get; set; }

    public Student Student { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
    public ICollection<SkillEvidence> SkillEvidences { get; set; } = new List<SkillEvidence>();
}
