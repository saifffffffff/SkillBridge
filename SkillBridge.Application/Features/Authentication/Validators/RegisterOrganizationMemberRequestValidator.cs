using FluentValidation;
using SkillBridge.Application.Features.Authentication.DTOs;

namespace SkillBridge.Application.Features.Authentication.Validators;

public class RegisterOrganizationMemberRequestValidator : AbstractValidator<RegisterOrganizationMemberRequest>
{
    public RegisterOrganizationMemberRequestValidator()
    {
        RuleFor(request => request.FullName).ValidFullName();
        RuleFor(request => request.Email).ValidEmail();
        RuleFor(request => request.Password).ValidNewPassword();
        RuleFor(request => request.Role).NotNull().IsInEnum();
        RuleFor(request => request.OrganizationName).NotEmpty().MaximumLength(150);
    }
}
