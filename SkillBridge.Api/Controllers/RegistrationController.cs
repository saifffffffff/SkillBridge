using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Application.Features.Authentication.Services;

namespace SkillBridge.Api.Controllers;

/// <summary>
/// Students and coordinators already have university accounts, so they only log in.
/// Employers and mentors are registered by a coordinator who is an admin.
/// </summary>
[ApiController]
[Route("api/auth/register")]
public class RegistrationController(RegistrationService registrationService) : ApiControllerBase
{
    [HttpPost("organization")]
    [Authorize(Policy = Permissions.RegisterMembers)]
    public async Task<IActionResult> RegisterOrganizationMember(RegisterOrganizationMemberRequest request)
    {
        var result = await registrationService.RegisterOrganizationMemberAsync(request);

        return HandleResult(result, StatusCodes.Status201Created);
    }
}
