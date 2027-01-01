using SkillBridge.Domain.Enums;

namespace SkillBridge.Application.Features.Applications.DTOs;

public record UpdateApplicationStatusRequest(ApplicationStatus? Status, string? Note);
