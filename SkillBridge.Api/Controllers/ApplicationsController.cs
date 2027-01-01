using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Applications.DTOs;
using SkillBridge.Application.Features.Applications.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class ApplicationsController(ApplicationService applicationService) : ApiControllerBase
{
    // ----- Student -----

    [HttpGet("projects/{projectId:int}/match")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> GetMatch(int projectId)
    {
        return HandleResult(await applicationService.GetMatchAsync(projectId));
    }

    [HttpPost("projects/{projectId:int}/applications")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> Apply(int projectId)
    {
        return HandleResult(await applicationService.ApplyAsync(projectId), StatusCodes.Status201Created);
    }

    [HttpGet("applications/mine")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> GetMine()
    {
        return HandleResult(await applicationService.GetMineAsync());
    }

    // ----- The student, the employer of the project, or a coordinator: the service checks -----

    [HttpGet("applications/{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return HandleResult(await applicationService.GetByIdAsync(id));
    }

    // ----- Coordinator: sees every application, but the employer decides -----

    [HttpGet("applications")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> GetAll()
    {
        return HandleResult(await applicationService.GetAllAsync());
    }

    // ----- Employer -----

    [HttpGet("projects/{projectId:int}/applications")]
    [Authorize(Policy = Permissions.Employ)]
    public async Task<IActionResult> GetApplicants(int projectId, int? skillId)
    {
        return HandleResult(await applicationService.GetApplicantsAsync(projectId, skillId));
    }

    [HttpPut("applications/{id:int}/status")]
    [Authorize(Policy = Permissions.Employ)]
    public async Task<IActionResult> UpdateStatus(int id, UpdateApplicationStatusRequest request)
    {
        return HandleResult(await applicationService.UpdateStatusAsync(id, request));
    }
}
