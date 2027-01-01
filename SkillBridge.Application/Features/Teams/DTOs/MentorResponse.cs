namespace SkillBridge.Application.Features.Teams.DTOs;

public record MentorResponse(int Id, string FullName, string? Expertise, int CurrentTeams, int MaxTeams);
