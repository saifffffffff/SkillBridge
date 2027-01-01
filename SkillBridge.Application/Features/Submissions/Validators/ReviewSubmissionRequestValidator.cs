using FluentValidation;
using SkillBridge.Application.Features.Submissions.DTOs;

namespace SkillBridge.Application.Features.Submissions.Validators;

public class ReviewSubmissionRequestValidator : AbstractValidator<ReviewSubmissionRequest>
{
    public ReviewSubmissionRequestValidator()
    {
        RuleFor(request => request.Decision).NotNull().IsInEnum();
        RuleFor(request => request.Feedback).NotEmpty();
    }
}
