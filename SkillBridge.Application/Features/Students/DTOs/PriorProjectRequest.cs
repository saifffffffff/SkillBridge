namespace SkillBridge.Application.Features.Students.DTOs;

public record PriorProjectRequest(string Title, string? Description, List<int> SkillIds);
