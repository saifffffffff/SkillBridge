using System.Security.Claims;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Common.Authorization;

namespace SkillBridge.Api.Identity;

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal User => httpContextAccessor.HttpContext!.User;

    public int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    public bool IsCoordinator => User.IsInRole(Roles.Coordinator);
}
