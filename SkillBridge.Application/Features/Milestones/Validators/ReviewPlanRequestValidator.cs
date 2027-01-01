using FluentValidation;
using SkillBridge.Application.Features.Milestones.DTOs;

namespace SkillBridge.Application.Features.Milestones.Validators;

public class ReviewPlanRequestValidator : AbstractValidator<ReviewPlanRequest>
{
    public ReviewPlanRequestValidator()
    {
        RuleFor(request => request.Confirmed).NotNull();
        RuleFor(request => request.Comment).NotEmpty().When(request => request.Confirmed == false);

        // The comment is sent inside a notification, which holds 500 characters.
        RuleFor(request => request.Comment).MaximumLength(200);
    }
}
