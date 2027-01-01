using FluentValidation;
using SkillBridge.Application.Features.Teams.DTOs;

namespace SkillBridge.Application.Features.Teams.Validators;

public class CreateTeamRequestValidator : AbstractValidator<CreateTeamRequest>
{
    public CreateTeamRequestValidator()
    {
        RuleFor(request => request.Members).NotEmpty();
        RuleForEach(request => request.Members).SetValidator(new TeamMemberRequestValidator());
    }
}
