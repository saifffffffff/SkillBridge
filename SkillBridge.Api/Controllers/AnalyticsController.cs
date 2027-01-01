using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Analytics.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Coordinator)]
[Route("api/analytics")]
public class AnalyticsController(AnalyticsService analyticsService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return HandleResult(await analyticsService.GetAsync());
    }
}
