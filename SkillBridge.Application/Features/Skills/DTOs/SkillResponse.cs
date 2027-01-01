using SkillBridge.Domain.Entities.Portfolio;

namespace SkillBridge.Application.Features.Skills.DTOs;

public record SkillResponse(int Id, string Name, string? Category)
{
    public static SkillResponse From(Skill skill) => new(skill.Id, skill.Name, skill.Category);
}
