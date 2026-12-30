using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Application.Features.Authentication.Services;

namespace SkillBridge.Api.Controllers;

[AllowAnonymous]
[ApiController]
[Route("api/auth/register")]
public class RegistrationController : ControllerBase
{
    private readonly IRegistrationService _registrationService;
    private readonly IValidator<RegisterStudentRequest> _studentValidator;
    private readonly IValidator<RegisterOrganizationMemberRequest> _memberValidator;

    public RegistrationController(
        IRegistrationService registrationService,
        IValidator<RegisterStudentRequest> studentValidator,
        IValidator<RegisterOrganizationMemberRequest> memberValidator)
    {
        _registrationService = registrationService;
        _studentValidator = studentValidator;
        _memberValidator = memberValidator;
    }

    [HttpPost("student")]
    public async Task<ActionResult<RegisterResponse>> RegisterStudent(RegisterStudentRequest request, CancellationToken cancellationToken)
    {
        var validation = await _studentValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));
        }

        return ToResponse(await _registrationService.RegisterStudentAsync(request, cancellationToken));
    }

    [HttpPost("organization")]
    public async Task<ActionResult<RegisterResponse>> RegisterOrganizationMember(RegisterOrganizationMemberRequest request, CancellationToken cancellationToken)
    {
        var validation = await _memberValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));
        }

        return ToResponse(await _registrationService.RegisterOrganizationMemberAsync(request, cancellationToken));
    }

    private ActionResult<RegisterResponse> ToResponse(RegisterResult result)
    {
        if (result.Account is null)
        {
            return Problem(title: "Registration failed", detail: result.Error, statusCode: StatusCodes.Status409Conflict);
        }

        return StatusCode(StatusCodes.Status201Created, result.Account);
    }
}
