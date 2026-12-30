namespace SkillBridge.Application.Features.Authentication.DTOs;

public record LoginResponse(string Token, DateTime ExpiresAt, int UserId, string FullName, string Role);
