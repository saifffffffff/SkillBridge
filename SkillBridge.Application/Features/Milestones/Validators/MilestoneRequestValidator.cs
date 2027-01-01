using FluentValidation;
using SkillBridge.Application.Features.Milestones.DTOs;

namespace SkillBridge.Application.Features.Milestones.Validators;

public class MilestoneRequestValidator : AbstractValidator<MilestoneRequest>
{
    public MilestoneRequestValidator()
    {
        RuleFor(request => request.Title).NotEmpty().MaximumLength(200);
        RuleFor(request => request.DueDate).NotEmpty();
        RuleFor(request => request.Tasks).NotEmpty();

        // Every task needs an owner, a deadline and acceptance criteria.
        RuleForEach(request => request.Tasks).ChildRules(task =>
        {
            task.RuleFor(item => item.Title).NotEmpty().MaximumLength(200);
            task.RuleFor(item => item.AssigneeId).NotEmpty();
            task.RuleFor(item => item.AcceptanceCriteria).NotEmpty();
            task.RuleFor(item => item.Deadline).NotEmpty();
        });
    }
}
