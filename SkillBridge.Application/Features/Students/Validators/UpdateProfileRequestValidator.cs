using FluentValidation;
using SkillBridge.Application.Features.Students.DTOs;

namespace SkillBridge.Application.Features.Students.Validators;

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(request => request.Major).MaximumLength(100);
        RuleFor(request => request.Phone).MaximumLength(20);
        RuleFor(request => request.Interests).MaximumLength(500);
        RuleFor(request => request.WeeklyHours).InclusiveBetween(1, 168);
        RuleFor(request => request.AvailableTo)
            .GreaterThanOrEqualTo(request => request.AvailableFrom)
            .When(request => request.AvailableFrom is not null && request.AvailableTo is not null);
    }
}
