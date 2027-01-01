using FluentValidation;
using SkillBridge.Application.Features.Students.DTOs;

namespace SkillBridge.Application.Features.Students.Validators;

public class PriorProjectRequestValidator : AbstractValidator<PriorProjectRequest>
{
    public PriorProjectRequestValidator()
    {
        RuleFor(request => request.Title).NotEmpty().MaximumLength(150);
    }
}
