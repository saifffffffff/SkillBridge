using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Skills.DTOs;
using SkillBridge.Application.Features.Skills.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/skills")]
public class SkillsController(SkillService skillService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return HandleResult(await skillService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return HandleResult(await skillService.GetByIdAsync(id));
    }

    [HttpPost]
    [Authorize(Policy = Permissions.ManageSkills)]
    public async Task<IActionResult> Create(SkillRequest request)
    {
        return HandleResult(await skillService.CreateAsync(request), StatusCodes.Status201Created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Permissions.ManageSkills)]
    public async Task<IActionResult> Update(int id, SkillRequest request)
    {
        return HandleResult(await skillService.UpdateAsync(id, request));
    }

    //[HttpDelete("{id:int}")]
    //[Authorize(Roles = Roles.Coordinator)]
    //public async Task<IActionResult> Delete(int id)
    //{
    //    return HandleResult(await skillService.DeleteAsync(id));
    //}
}
