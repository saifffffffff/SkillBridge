namespace SkillBridge.Application.Features.Students.DTOs;

public record UpdateProfileRequest(
    string? Major,
    string? Phone,
    string? Interests,
    DateOnly? AvailableFrom,
    DateOnly? AvailableTo,
    int? WeeklyHours);
