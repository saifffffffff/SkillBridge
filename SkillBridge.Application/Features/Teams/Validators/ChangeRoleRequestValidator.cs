using FluentValidation;
using SkillBridge.Application.Features.Teams.DTOs;

namespace SkillBridge.Application.Features.Teams.Validators;

public class ChangeRoleRequestValidator : AbstractValidator<ChangeRoleRequest>
{
    public ChangeRoleRequestValidator()
    {
        RuleFor(request => request.RoleTitle).NotEmpty().MaximumLength(80);
    }
}
