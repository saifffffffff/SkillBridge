using FluentValidation;
using SkillBridge.Application.Features.Teams.DTOs;

namespace SkillBridge.Application.Features.Teams.Validators;

public class TeamMemberRequestValidator : AbstractValidator<TeamMemberRequest>
{
    public TeamMemberRequestValidator()
    {
        RuleFor(request => request.RoleTitle).NotEmpty().MaximumLength(80);
    }
}
