using FluentValidation;

namespace SkillBridge.Application.Features.Authentication.Validators;

/// <summary>Rules shared by every registration form.</summary>
public static class AccountRules
{
    public static IRuleBuilderOptions<T, string> ValidFullName<T>(this IRuleBuilder<T, string> rule)
    {
        return rule.NotEmpty().MaximumLength(120);
    }

    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule)
    {
        return rule.NotEmpty().EmailAddress().MaximumLength(255);
    }

    public static IRuleBuilderOptions<T, string> ValidNewPassword<T>(this IRuleBuilder<T, string> rule)
    {
        return rule.NotEmpty().MinimumLength(8).MaximumLength(128);
    }
}
