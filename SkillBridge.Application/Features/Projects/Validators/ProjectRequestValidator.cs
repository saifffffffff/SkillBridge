using FluentValidation;
using SkillBridge.Application.Features.Projects.DTOs;

namespace SkillBridge.Application.Features.Projects.Validators;

public class ProjectRequestValidator : AbstractValidator<ProjectRequest>
{
    public ProjectRequestValidator()
    {
        RuleFor(request => request.Title).NotEmpty().MaximumLength(200);
        RuleFor(request => request.Description).NotEmpty();
        RuleFor(request => request.SkillIds).NotEmpty();
        RuleFor(request => request.DurationWeeks).GreaterThan(0);
        RuleFor(request => request.Capacity).GreaterThan(0);
        RuleFor(request => request.ExpectedOutputs).NotEmpty();
        RuleFor(request => request.MentorshipCommitment).NotEmpty();
        RuleFor(request => request.WeeklyHours).GreaterThan(0);
        RuleFor(request => request.ExpiresAt)
            .Must(date => date is null || date >= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("The last day to apply cannot be in the past.");
    }
}
