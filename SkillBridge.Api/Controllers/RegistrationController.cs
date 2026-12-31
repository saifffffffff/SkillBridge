using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Application.Features.Authentication.Services;

namespace SkillBridge.Api.Controllers;


[ApiController]
[Route("api/auth/register")]
public class RegistrationController (IRegistrationService registrationService) : ApiControllerBase
{
    

  
    
    [HttpPost("student")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> RegisterStudent(RegisterStudentRequest request, CancellationToken cancellationToken)
    {

        var result = await registrationService.RegisterStudentAsync(request, cancellationToken);

        return HandleResult(result, StatusCodes.Status201Created);
    }

    [HttpPost("organization")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> RegisterOrganizationMember(RegisterOrganizationMemberRequest request, CancellationToken cancellationToken)
    {
       
        var result = await registrationService.RegisterOrganizationMemberAsync(request, cancellationToken);

        return HandleResult(result, StatusCodes.Status201Created);
    }
}
