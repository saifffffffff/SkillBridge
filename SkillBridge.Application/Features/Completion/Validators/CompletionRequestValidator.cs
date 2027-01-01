using FluentValidation;
using SkillBridge.Application.Features.Completion.DTOs;

namespace SkillBridge.Application.Features.Completion.Validators;

public class CompletionRequestValidator : AbstractValidator<CompletionRequest>
{
    public CompletionRequestValidator()
    {
        RuleFor(request => request.FinalEvaluation).NotEmpty();
    }
}
