using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Features.Notifications.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/notifications")]
public class NotificationsController(NotificationService notificationService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        return HandleResult(await notificationService.GetMineAsync());
    }

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        return HandleResult(await notificationService.MarkAsReadAsync(id));
    }
}
