namespace SkillBridge.Application.Features.Students.DTOs;

public record StudentProfileResponse(
    int StudentId,
    string FullName,
    string Email,
    string? Phone,
    string UniversityNumber,
    string? Major,
    string? Interests,
    DateOnly? AvailableFrom,
    DateOnly? AvailableTo,
    int? WeeklyHours,
    List<StudentSkillResponse> Skills,
    List<PriorProjectResponse> PriorProjects);
