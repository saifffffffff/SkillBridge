using SkillBridge.Application.Features.Skills.DTOs;
using SkillBridge.Domain.Entities.Portfolio;

namespace SkillBridge.Application.Features.Students.DTOs;

public record PriorProjectResponse(int Id, string Title, string? Description, List<SkillResponse> Skills)
{
    public static PriorProjectResponse From(PriorProject priorProject)
    {
        return new PriorProjectResponse(
            priorProject.Id,
            priorProject.Title,
            priorProject.Description,
            priorProject.Skills.Select(SkillResponse.From).ToList());
    }
}
