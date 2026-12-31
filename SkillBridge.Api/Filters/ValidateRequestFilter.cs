using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace SkillBridge.Api.Filters;

public class ValidateRequestFilter : IAsyncActionFilter
{

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {

        context.ActionArguments.TryGetValue("request" , out var model) ;

        if (model is null) // action has not a request dto
        {
            await next();
            return;
        }

        // requesting the validator service dynamically
        var modelType = model.GetType();

        var validatorType = typeof(IValidator<>).MakeGenericType(modelType);

        var validator = (IValidator?)context.HttpContext.RequestServices.GetService(validatorType);

        if (validator is null) // not all actions meant to have a validator
        {
            await next();
            return;
        }
            
        var result = await validator.ValidateAsync(new ValidationContext<object>(model));

        
        if (!result.IsValid)
        {
            context.Result = new BadRequestObjectResult(new ValidationProblemDetails(result.ToDictionary()));
            return;
        }
        
     
        await next();

        

    }
}
