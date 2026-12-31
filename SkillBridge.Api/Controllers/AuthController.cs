using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Api.Extensions;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Application.Features.Authentication.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ApiControllerBase
{

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        //no need for this the validation result filter will handle it 

        //var validation = await loginValidator.ValidateAsync(request, cancellationToken);
        //if (!validation.IsValid)
        //{
        //    return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));
        //}

        var response = await authService.LoginAsync(request, cancellationToken);
        
        
        // replaced with result pattern

        //if (response is null)
        //{
        //    return Problem(
        //        title: "Login failed",
        //        detail: "Wrong email or password, or the account is not active.",
        //        statusCode: StatusCodes.Status401Unauthorized);
        //}

        return HandleResult(response);
    }

    [HttpGet("me")]
    [Authorize(Roles= Roles.OrganizationMember , Policy = Permissions.Employ)]
    
    public ActionResult<CurrentUserResponse> Me()
    {
        return Ok(new CurrentUserResponse(
            1,//User.GetUserId(),
            User.FindFirstValue("name")!,
            User.FindFirstValue("email")!,
            User.FindFirstValue("role")!));
    }
}
