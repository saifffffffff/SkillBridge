using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Features.Skills.DTOs;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/skills")]
public class SkillsController(ISkillRepository skills) : ApiControllerBase
{
    // Only reads a list, without any business rule, so there is no service for it.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var all = await skills.GetAllAsync();

        return Ok(all.OrderBy(skill => skill.Name).Select(SkillResponse.From));
    }
}
