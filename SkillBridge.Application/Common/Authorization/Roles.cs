using SkillBridge.Domain.Enums;

namespace SkillBridge.Application.Common.Authorization;

public static class Roles
{
    public const string Student = nameof(UserRole.Student);
    public const string OrganizationMember =nameof(UserRole.OrganizationMember);
    public const string Coordinator = nameof(UserRole.Coordinator);
    
}
