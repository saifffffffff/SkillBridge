using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Entities.Opportunities;
using SkillBridge.Domain.Entities.Teamwork;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Domain.Entities.Accounts;

public class Student
{
    public int UserId { get; set; }
    public string UniversityNumber { get; set; } = string.Empty;
    public string? Major { get; set; }
    public DateOnly? AvailableFrom { get; set; }
    public DateOnly? AvailableTo { get; set; }
    public int? WeeklyHours { get; set; }
    public string? Interests { get; set; }

    public User User { get; set; } = null!;
    public ICollection<StudentSkill> StudentSkills { get; set; } = new List<StudentSkill>();
    public ICollection<PriorProject> PriorProjects { get; set; } = new List<PriorProject>();
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}
