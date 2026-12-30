using System.Security.Claims;

namespace SkillBridge.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>The id of the logged-in user, read from the token.</summary>
    public static int GetUserId(this ClaimsPrincipal user)
    {
        return int.Parse(user.FindFirstValue("sub")!);
    }
}
