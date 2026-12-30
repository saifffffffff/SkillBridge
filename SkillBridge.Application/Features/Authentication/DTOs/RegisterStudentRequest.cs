namespace SkillBridge.Application.Features.Authentication.DTOs;

public record RegisterStudentRequest(
    string FullName,
    string Email,
    string Password,
    string UniversityNumber,
    string? Major);
