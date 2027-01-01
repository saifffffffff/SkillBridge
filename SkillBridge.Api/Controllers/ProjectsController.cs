using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Projects.DTOs;
using SkillBridge.Application.Features.Projects.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects")]
public class ProjectsController(ProjectService projectService) : ApiControllerBase
{
    // ----- Employer -----

    [HttpPost]
    [Authorize(Policy = Permissions.Employ)]
    public async Task<IActionResult> Create(ProjectRequest request)
    {
        return HandleResult(await projectService.CreateAsync(request), StatusCodes.Status201Created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Permissions.Employ)]
    public async Task<IActionResult> Update(int id, ProjectRequest request)
    {
        return HandleResult(await projectService.UpdateAsync(id, request));
    }

    [HttpGet("mine")]
    [Authorize(Policy = Permissions.Employ)]
    public async Task<IActionResult> GetMine()
    {
        return HandleResult(await projectService.GetMineAsync());
    }

    // ----- Student -----

    [HttpGet]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> Search([FromQuery] SearchProjectsRequest request)
    {
        return HandleResult(await projectService.SearchAsync(request));
    }

    // ----- Any role: the service checks who can see the project -----

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return HandleResult(await projectService.GetByIdAsync(id));
    }

    [HttpGet("{id:int}/reviews")]
    public async Task<IActionResult> GetReviews(int id)
    {
        return HandleResult(await projectService.GetReviewsAsync(id));
    }

    // ----- Coordinator -----

    [HttpGet("pending")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> GetPending()
    {
        return HandleResult(await projectService.GetPendingAsync());
    }

    [HttpGet("expired")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> GetExpired()
    {
        return HandleResult(await projectService.GetExpiredAsync());
    }

    [HttpPost("{id:int}/reviews")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> Review(int id, ReviewProjectRequest request)
    {
        return HandleResult(await projectService.ReviewAsync(id, request));
    }

    [HttpPost("{id:int}/archive")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> Archive(int id)
    {
        return HandleResult(await projectService.ArchiveAsync(id));
    }
}
