namespace SkillBridge.Application.Features.Milestones.DTOs;

/// <summary>A milestone with its tasks. AssigneeId is the id of the team member who does the task.</summary>
public record MilestoneRequest(string Title, string? Description, DateOnly DueDate, List<TaskRequest> Tasks);

public record TaskRequest(string Title, int AssigneeId, string AcceptanceCriteria, DateOnly Deadline);
