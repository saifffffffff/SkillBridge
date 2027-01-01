using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Milestones.DTOs;
using SkillBridge.Application.Features.Milestones.Services;

namespace SkillBridge.Api.Controllers;

/// <summary>The service checks that the user is in the team, is its mentor, or is a coordinator.</summary>
[ApiController]
[Authorize]
[Route("api")]
public class MilestonesController(MilestoneService milestoneService) : ApiControllerBase
{
    [HttpGet("projects/{projectId:int}/milestones")]
    public async Task<IActionResult> GetByProject(int projectId)
    {
        return HandleResult(await milestoneService.GetByProjectAsync(projectId));
    }

    [HttpPost("projects/{projectId:int}/milestones")]
    public async Task<IActionResult> Create(int projectId, MilestoneRequest request)
    {
        return HandleResult(await milestoneService.CreateAsync(projectId, request), StatusCodes.Status201Created);
    }

    [HttpPut("milestones/{id:int}")]
    public async Task<IActionResult> Update(int id, MilestoneRequest request)
    {
        return HandleResult(await milestoneService.UpdateAsync(id, request));
    }

    [HttpPost("milestones/{id:int}/plan-review")]
    [Authorize(Policy = Permissions.Mentor)]
    public async Task<IActionResult> ReviewPlan(int id, ReviewPlanRequest request)
    {
        return HandleResult(await milestoneService.ReviewPlanAsync(id, request));
    }

    [HttpPut("milestones/{id:int}/skills")]
    public async Task<IActionResult> SetSkills(int id, MilestoneSkillsRequest request)
    {
        return HandleResult(await milestoneService.SetSkillsAsync(id, request));
    }

    [HttpGet("tasks/mine")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> GetMyTasks()
    {
        return HandleResult(await milestoneService.GetMyTasksAsync());
    }
}
