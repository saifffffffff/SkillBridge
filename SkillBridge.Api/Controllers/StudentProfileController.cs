using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Students.DTOs;
using SkillBridge.Application.Features.Students.Services;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Student)]
[Route("api/students/me")]
public class StudentProfileController(StudentProfileService profileService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return HandleResult(await profileService.GetAsync());
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateProfileRequest request)
    {
        return HandleResult(await profileService.UpdateAsync(request));
    }

    [HttpPut("skills/{skillId:int}")]
    public async Task<IActionResult> SaveSkill(int skillId, StudentSkillRequest request)
    {
        return HandleResult(await profileService.SaveSkillAsync(skillId, request));
    }

    [HttpDelete("skills/{skillId:int}")]
    public async Task<IActionResult> DeleteSkill(int skillId)
    {
        return HandleResult(await profileService.DeleteSkillAsync(skillId));
    }

    [HttpPost("skills/{skillId:int}/evidence")]
    public async Task<IActionResult> AddEvidence(int skillId, EvidenceRequest request)
    {
        return HandleResult(await profileService.AddEvidenceAsync(skillId, request), StatusCodes.Status201Created);
    }

    [HttpPut("evidence/{evidenceId:int}")]
    public async Task<IActionResult> UpdateEvidence(int evidenceId, EvidenceRequest request)
    {
        return HandleResult(await profileService.UpdateEvidenceAsync(evidenceId, request));
    }

    [HttpDelete("evidence/{evidenceId:int}")]
    public async Task<IActionResult> DeleteEvidence(int evidenceId)
    {
        return HandleResult(await profileService.DeleteEvidenceAsync(evidenceId));
    }

    [HttpPost("prior-projects")]
    public async Task<IActionResult> AddPriorProject(PriorProjectRequest request)
    {
        return HandleResult(await profileService.AddPriorProjectAsync(request), StatusCodes.Status201Created);
    }

    [HttpPut("prior-projects/{priorProjectId:int}")]
    public async Task<IActionResult> UpdatePriorProject(int priorProjectId, PriorProjectRequest request)
    {
        return HandleResult(await profileService.UpdatePriorProjectAsync(priorProjectId, request));
    }

    [HttpDelete("prior-projects/{priorProjectId:int}")]
    public async Task<IActionResult> DeletePriorProject(int priorProjectId)
    {
        return HandleResult(await profileService.DeletePriorProjectAsync(priorProjectId));
    }
}
