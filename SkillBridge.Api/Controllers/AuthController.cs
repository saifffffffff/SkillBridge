using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Application.Features.Authentication.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService authService, ICurrentUser currentUser) : ApiControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        return HandleResult(await authService.LoginAsync(request));
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        return Ok(new CurrentUserResponse(
            currentUser.UserId,
            User.FindFirstValue("name")!,
            User.FindFirstValue(ClaimTypes.Email)!,
            User.FindFirstValue(ClaimTypes.Role)!));
    }
}
