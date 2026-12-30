namespace SkillBridge.Application.Features.Authentication.DTOs;

public record CurrentUserResponse(int UserId, string FullName, string Email, string Role);
