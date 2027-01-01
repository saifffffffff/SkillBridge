using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;

namespace SkillBridge.Domain.Entities.Portfolio;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }

    public ICollection<StudentSkill> StudentSkills { get; set; } = new List<StudentSkill>();
    public ICollection<PriorProject> PriorProjects { get; set; } = new List<PriorProject>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
    public ICollection<TeamMember> CompletionTeamMembers { get; set; } = new List<TeamMember>();
}
