using FluentValidation;
using SkillBridge.Application.Features.Applications.DTOs;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Application.Features.Applications.Validators;

public class UpdateApplicationStatusRequestValidator : AbstractValidator<UpdateApplicationStatusRequest>
{
    public UpdateApplicationStatusRequestValidator()
    {
        RuleFor(request => request.Status)
            .NotNull()
            .Must(status => status is null
                or ApplicationStatus.EligibilityCheck
                or ApplicationStatus.Shortlisted
                or ApplicationStatus.Accepted
                or ApplicationStatus.Rejected)
            .WithMessage("The status must be EligibilityCheck, Shortlisted, Accepted or Rejected.");

        // The final decision is saved with its reason.
        RuleFor(request => request.Note)
            .NotEmpty()
            .When(request => request.Status is ApplicationStatus.Accepted or ApplicationStatus.Rejected);
    }
}
