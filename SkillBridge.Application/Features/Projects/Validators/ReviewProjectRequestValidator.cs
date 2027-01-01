using FluentValidation;
using SkillBridge.Application.Features.Projects.DTOs;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Application.Features.Projects.Validators;

public class ReviewProjectRequestValidator : AbstractValidator<ReviewProjectRequest>
{
    public ReviewProjectRequestValidator()
    {
        RuleFor(request => request.Decision)
            .NotNull()
            .IsInEnum()
            .NotEqual(BriefDecision.Archived).WithMessage("Use the archive endpoint to archive a project.");

        // The employer must know what to complete, or why the project was rejected.
        RuleFor(request => request.Comment)
            .NotEmpty()
            .When(request => request.Decision != BriefDecision.Approved);
    }
}
