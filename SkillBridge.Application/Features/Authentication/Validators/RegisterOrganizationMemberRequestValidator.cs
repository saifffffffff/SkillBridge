using FluentValidation;
using SkillBridge.Application.Features.Authentication.DTOs;

namespace SkillBridge.Application.Features.Authentication.Validators;

public class RegisterOrganizationMemberRequestValidator : AbstractValidator<RegisterOrganizationMemberRequest>
{
    public RegisterOrganizationMemberRequestValidator()
    {
        RuleFor(request => request.FullName).NotEmpty().MaximumLength(120);
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(request => request.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(request => request.Role).NotNull().IsInEnum();
        RuleFor(request => request.OrganizationName).NotEmpty().MaximumLength(150);
    }
}
