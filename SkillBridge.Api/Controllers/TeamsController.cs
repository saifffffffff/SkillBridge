using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Teams.DTOs;
using SkillBridge.Application.Features.Teams.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class TeamsController(TeamService teamService) : ApiControllerBase
{
    // ----- Coordinator -----

    [HttpGet("projects/{projectId:int}/accepted-students")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> GetAcceptedStudents(int projectId)
    {
        return HandleResult(await teamService.GetAcceptedStudentsAsync(projectId));
    }

    [HttpGet("mentors")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> GetMentors()
    {
        return HandleResult(await teamService.GetMentorsAsync());
    }

    [HttpPost("projects/{projectId:int}/team")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> Create(int projectId, CreateTeamRequest request)
    {
        return HandleResult(await teamService.CreateAsync(projectId, request), StatusCodes.Status201Created);
    }

    [HttpPost("projects/{projectId:int}/team/members")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> AddMember(int projectId, TeamMemberRequest request)
    {
        return HandleResult(await teamService.AddMemberAsync(projectId, request), StatusCodes.Status201Created);
    }

    [HttpPut("projects/{projectId:int}/team/members/{memberId:int}")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> ChangeRole(int projectId, int memberId, ChangeRoleRequest request)
    {
        return HandleResult(await teamService.ChangeRoleAsync(projectId, memberId, request));
    }

    [HttpPut("projects/{projectId:int}/team/mentor")]
    [Authorize(Roles = Roles.Coordinator)]
    public async Task<IActionResult> AssignMentor(int projectId, AssignMentorRequest request)
    {
        return HandleResult(await teamService.AssignMentorAsync(projectId, request));
    }

    // ----- Student -----

    [HttpPost("projects/{projectId:int}/team/join")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> Join(int projectId)
    {
        return HandleResult(await teamService.JoinAsync(projectId));
    }

    [HttpPost("projects/{projectId:int}/team/decline")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> Decline(int projectId)
    {
        return HandleResult(await teamService.DeclineAsync(projectId));
    }

    // ----- Any role: the service checks who can see the team -----

    [HttpGet("projects/{projectId:int}/team")]
    public async Task<IActionResult> Get(int projectId)
    {
        return HandleResult(await teamService.GetAsync(projectId));
    }

    [HttpGet("teams/mine")]
    public async Task<IActionResult> GetMine()
    {
        return HandleResult(await teamService.GetMineAsync());
    }
}
