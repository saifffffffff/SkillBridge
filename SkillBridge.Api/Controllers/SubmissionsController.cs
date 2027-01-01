using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Submissions.DTOs;
using SkillBridge.Application.Features.Submissions.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class SubmissionsController(SubmissionService submissionService) : ApiControllerBase
{
    // ----- Student: a form with "link", "progressNote" and "file" -----

    [HttpPost("tasks/{taskId:int}/submissions")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> Submit(int taskId, [FromForm] SubmitWorkRequest request, IFormFile? file)
    {
        await using var content = file?.OpenReadStream();
        var result = await submissionService.SubmitAsync(taskId, request, content, Path.GetFileName(file?.FileName));

        return HandleResult(result, StatusCodes.Status201Created);
    }

    // ----- Mentor -----

    [HttpGet("submissions/to-review")]
    [Authorize(Policy = Permissions.Mentor)]
    public async Task<IActionResult> GetWaitingForReview()
    {
        return HandleResult(await submissionService.GetWaitingForReviewAsync());
    }

    [HttpPost("submissions/{id:int}/review")]
    [Authorize(Policy = Permissions.Mentor)]
    public async Task<IActionResult> Review(int id, ReviewSubmissionRequest request)
    {
        return HandleResult(await submissionService.ReviewAsync(id, request));
    }

    // ----- Any role: the service checks who can see the team's work -----

    [HttpGet("tasks/{taskId:int}/submissions")]
    public async Task<IActionResult> GetHistory(int taskId)
    {
        return HandleResult(await submissionService.GetHistoryAsync(taskId));
    }

    [HttpGet("submissions/items/{itemId:int}/file")]
    public async Task<IActionResult> Download(int itemId)
    {
        var result = await submissionService.GetFileAsync(itemId);
        if (!result.IsSuccess)
        {
            return HandleResult(result);
        }

        return File(result.Value!.Content, "application/octet-stream", result.Value.FileName);
    }
}
