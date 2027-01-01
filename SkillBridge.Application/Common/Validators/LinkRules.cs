using FluentValidation;

namespace SkillBridge.Application.Common.Validators;

/// <summary>The link rule shared by skill evidence and deliverables.</summary>
public static class LinkRules
{
    public static IRuleBuilderOptions<T, string?> ValidLink<T>(this IRuleBuilder<T, string?> rule)
    {
        return rule
            .MaximumLength(500)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri) && (uri.Scheme == "http" || uri.Scheme == "https"))
            .WithMessage("The link must start with http:// or https://.");
    }
}
