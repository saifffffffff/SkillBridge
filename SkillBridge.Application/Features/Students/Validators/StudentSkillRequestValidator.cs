using FluentValidation;
using SkillBridge.Application.Features.Students.DTOs;

namespace SkillBridge.Application.Features.Students.Validators;

public class StudentSkillRequestValidator : AbstractValidator<StudentSkillRequest>
{
    public StudentSkillRequestValidator()
    {
        RuleFor(request => request.Level).NotNull().IsInEnum();
    }
}
