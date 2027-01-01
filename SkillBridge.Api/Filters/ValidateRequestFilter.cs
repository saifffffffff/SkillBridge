using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SkillBridge.Api.Filters;

/// <summary>Runs the validator of the action's "request" parameter, when it has one, before the action.</summary>
public class ValidateRequestFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.ActionArguments.TryGetValue("request", out var request) && request is not null)
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());

            if (context.HttpContext.RequestServices.GetService(validatorType) is IValidator validator)
            {
                var result = await validator.ValidateAsync(new ValidationContext<object>(request));
                if (!result.IsValid)
                {
                    context.Result = new BadRequestObjectResult(new ValidationProblemDetails(result.ToDictionary()));
                    return;
                }
            }
        }

        await next();
    }
}
