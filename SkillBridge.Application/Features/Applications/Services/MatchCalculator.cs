using SkillBridge.Application.Features.Applications.DTOs;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Opportunities;

namespace SkillBridge.Application.Features.Applications.Services;

/// <summary>Compares a project with a student's declared skills and availability.</summary>
public static class MatchCalculator
{
    public static MatchResponse Calculate(Project project, Student student)
    {
        var studentSkillIds = student.StudentSkills.Select(studentSkill => studentSkill.SkillId).ToList();
        var matchedSkills = project.Skills.Where(skill => studentSkillIds.Contains(skill.Id)).Select(skill => skill.Name).ToList();
        var missingSkills = project.Skills.Where(skill => !studentSkillIds.Contains(skill.Id)).Select(skill => skill.Name).ToList();
        var endDate = project.StartDate?.AddDays(project.DurationWeeks * 7);

        var reasons = new List<string>();

        if (missingSkills.Count > 0)
        {
            reasons.Add($"Missing skills: {string.Join(", ", missingSkills)}.");
        }

        if (project.WeeklyHours is not null && (student.WeeklyHours is null || student.WeeklyHours < project.WeeklyHours))
        {
            reasons.Add($"The project needs {project.WeeklyHours} hours a week.");
        }

        if (project.StartDate is not null
            && (student.AvailableFrom is null || student.AvailableTo is null
                || student.AvailableFrom > project.StartDate || student.AvailableTo < endDate))
        {
            reasons.Add($"The project runs from {project.StartDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}.");
        }

        return new MatchResponse(
            reasons.Count == 0,
            matchedSkills,
            missingSkills,
            project.WeeklyHours,
            student.WeeklyHours,
            project.StartDate,
            endDate,
            student.AvailableFrom,
            student.AvailableTo,
            reasons);
    }
}
