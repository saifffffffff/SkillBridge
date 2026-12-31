using Microsoft.AspNetCore.Mvc;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Api.Controllers;

public class ApiControllerBase : ControllerBase
{
    protected IActionResult HandleResult<T>(Result<T> result, int successStatusCode = StatusCodes.Status200OK)
    {
        ArgumentNullException.ThrowIfNull(result);

        if (result.IsSuccess)
        {
            return StatusCode(successStatusCode, result.Value);
        }

        return HandleError(result.Error!);
    }

    private ObjectResult HandleError(Error error)
    {
        var problemDetails = new ProblemDetails
        {
            Status = error.StatusCode,
            Title = error.Title,
            Detail = error.Message
        };

        problemDetails.Extensions["code"] = error.Code;

        return new ObjectResult(problemDetails)
        {
            StatusCode = error.StatusCode,
            ContentTypes = { "application/problem+json" }
        };
    }
}
