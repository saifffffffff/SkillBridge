namespace SkillBridge.Application.Features.Authentication.DTOs;

public record RegisterResponse(int UserId, string FullName, string Email, string Role);
