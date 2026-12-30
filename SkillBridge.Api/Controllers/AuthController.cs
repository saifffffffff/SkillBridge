using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Api.Extensions;
using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Application.Features.Authentication.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<LoginRequest> _loginValidator;

    public AuthController(IAuthService authService, IValidator<LoginRequest> loginValidator)
    {
        _authService = authService;
        _loginValidator = loginValidator;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var validation = await _loginValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));
        }

        var response = await _authService.LoginAsync(request, cancellationToken);
        if (response is null)
        {
            return Problem(
                title: "Login failed",
                detail: "Wrong email or password, or the account is not active.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(response);
    }

    [HttpGet("me")]
    public ActionResult<CurrentUserResponse> Me()
    {
        return Ok(new CurrentUserResponse(
            User.GetUserId(),
            User.FindFirstValue("name")!,
            User.FindFirstValue("email")!,
            User.FindFirstValue("role")!));
    }
}
