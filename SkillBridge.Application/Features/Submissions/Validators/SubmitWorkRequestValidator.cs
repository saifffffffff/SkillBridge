using FluentValidation;
using SkillBridge.Application.Common.Validators;
using SkillBridge.Application.Features.Submissions.DTOs;

namespace SkillBridge.Application.Features.Submissions.Validators;

public class SubmitWorkRequestValidator : AbstractValidator<SubmitWorkRequest>
{
    public SubmitWorkRequestValidator()
    {
        RuleFor(request => request.Link).ValidLink().When(request => !string.IsNullOrEmpty(request.Link));
    }
}
