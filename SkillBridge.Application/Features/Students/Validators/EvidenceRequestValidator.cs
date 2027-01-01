using FluentValidation;
using SkillBridge.Application.Common.Validators;
using SkillBridge.Application.Features.Students.DTOs;

namespace SkillBridge.Application.Features.Students.Validators;

public class EvidenceRequestValidator : AbstractValidator<EvidenceRequest>
{
    public EvidenceRequestValidator()
    {
        RuleFor(request => request.Title).NotEmpty().MaximumLength(150);
        RuleFor(request => request.Url).NotEmpty().ValidLink();
    }
}
