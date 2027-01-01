using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Portfolio.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Student)]
[Route("api/students/me/portfolio")]
public class PortfolioController(PortfolioService portfolioService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        return HandleResult(await portfolioService.GetMineAsync());
    }
}
