using SkillBridge.Application.Features.Skills.DTOs;

namespace SkillBridge.Application.Features.Milestones.DTOs;

public record TaskResponse(int Id, string Title, string AssigneeName, string AcceptanceCriteria, DateOnly Deadline, string Status);

public record MilestoneResponse(
    int Id,
    int ProjectId,
    string Title,
    string? Description,
    DateOnly DueDate,
    string Status,
    List<TaskResponse> Tasks,
    List<SkillResponse> DemonstratedSkills);
