namespace SkillBridge.Application.Features.Milestones.DTOs;

public record MyTaskResponse(
    int Id,
    string Title,
    string AcceptanceCriteria,
    DateOnly Deadline,
    string Status,
    string MilestoneTitle,
    string MilestoneStatus,
    int ProjectId,
    string ProjectTitle);
