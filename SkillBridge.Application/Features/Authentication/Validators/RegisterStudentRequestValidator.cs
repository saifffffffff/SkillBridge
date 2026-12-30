using FluentValidation;
using SkillBridge.Application.Features.Authentication.DTOs;

namespace SkillBridge.Application.Features.Authentication.Validators;

public class RegisterStudentRequestValidator : AbstractValidator<RegisterStudentRequest>
{
    public RegisterStudentRequestValidator()
    {
        RuleFor(request => request.FullName).ValidFullName();
        RuleFor(request => request.Email).ValidEmail();
        RuleFor(request => request.Password).ValidNewPassword();
        RuleFor(request => request.UniversityNumber).NotEmpty().MaximumLength(20);
        RuleFor(request => request.Major).MaximumLength(100);
    }
}
