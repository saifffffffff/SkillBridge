using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Completion.DTOs;
using SkillBridge.Application.Features.Completion.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects/{projectId:int}/completion")]
public class CompletionController(CompletionService completionService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(int projectId)
    {
        return HandleResult(await completionService.GetAsync(projectId));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Mentor)]
    public async Task<IActionResult> RequestCompletion(int projectId, CompletionRequest request)
    {
        return HandleResult(await completionService.RequestAsync(projectId, request));
    }

    [HttpPost("review")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> Review(int projectId, ReviewCompletionRequest request)
    {
        return HandleResult(await completionService.ReviewAsync(projectId, request));
    }
}
