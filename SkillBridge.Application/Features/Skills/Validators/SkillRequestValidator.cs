using FluentValidation;
using SkillBridge.Application.Features.Skills.DTOs;

namespace SkillBridge.Application.Features.Skills.Validators;

public class SkillRequestValidator : AbstractValidator<SkillRequest>
{
    public SkillRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Category).MaximumLength(100);
    }
}
