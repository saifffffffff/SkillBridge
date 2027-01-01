using SkillBridge.Domain.Entities.Portfolio;

namespace SkillBridge.Application.Features.Students.DTOs;

public record EvidenceResponse(int Id, string Title, string Url);

public record StudentSkillResponse(int SkillId, string Name, string Level, List<EvidenceResponse> Evidence)
{
    public static StudentSkillResponse From(StudentSkill studentSkill)
    {
        return new StudentSkillResponse(
            studentSkill.SkillId,
            studentSkill.Skill.Name,
            studentSkill.Level.ToString(),
            studentSkill.SkillEvidences.Select(evidence => new EvidenceResponse(evidence.Id, evidence.Title, evidence.Url)).ToList());
    }
}
