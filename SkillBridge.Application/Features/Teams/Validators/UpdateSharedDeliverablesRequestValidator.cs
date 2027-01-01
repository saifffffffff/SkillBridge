using FluentValidation;
using SkillBridge.Application.Features.Teams.DTOs;

namespace SkillBridge.Application.Features.Teams.Validators;

public class UpdateSharedDeliverablesRequestValidator : AbstractValidator<UpdateSharedDeliverablesRequest>
{
    public UpdateSharedDeliverablesRequestValidator()
    {
        RuleFor(request => request.SharedDeliverables).MaximumLength(4000);
    }
}
