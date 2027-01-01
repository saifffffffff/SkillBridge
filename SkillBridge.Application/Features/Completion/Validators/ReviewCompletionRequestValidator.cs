using FluentValidation;
using SkillBridge.Application.Features.Completion.DTOs;

namespace SkillBridge.Application.Features.Completion.Validators;

public class ReviewCompletionRequestValidator : AbstractValidator<ReviewCompletionRequest>
{
    public ReviewCompletionRequestValidator()
    {
        RuleFor(request => request.Confirmed).NotNull();
        RuleFor(request => request.Comment).NotEmpty().When(request => request.Confirmed == false);
    }
}
