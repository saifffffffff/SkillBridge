using SkillBridge.Domain.Enums;

namespace SkillBridge.Application.Features.Projects.DTOs;

public record ReviewProjectRequest(BriefDecision? Decision, string? Comment);
