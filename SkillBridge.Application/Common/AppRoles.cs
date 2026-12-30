using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Application.Common;

/// <summary>The four roles from FR 4, as written in the token and in [Authorize].</summary>
public static class AppRoles
{
    public const string Student = "Student";
    public const string Employer = "Employer";
    public const string Mentor = "Mentor";
    public const string Coordinator = "Coordinator";

    /// <summary>The user must be loaded with its OrganizationMember.</summary>
    public static string For(User user)
    {
        return user.Role switch
        {
            UserRole.Student => Student,
            UserRole.Coordinator => Coordinator,
            UserRole.OrganizationMember when user.OrganizationMember?.CanEmploy == true => Employer,
            UserRole.OrganizationMember when user.OrganizationMember?.CanMentor == true => Mentor,
            _ => throw new InvalidOperationException($"User {user.Id} has no usable role.")
        };
    }
}
