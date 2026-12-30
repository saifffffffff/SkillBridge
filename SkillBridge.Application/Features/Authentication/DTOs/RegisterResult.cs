namespace SkillBridge.Application.Features.Authentication.DTOs;

/// <summary>Holds the new account, or the reason it was not created.</summary>
public record RegisterResult(RegisterResponse? Account, string? Error);
