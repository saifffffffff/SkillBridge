namespace SkillBridge.Application.Features.Authentication.DTOs;

public record RegisterOrganizationMemberRequest(
    string FullName,
    string Email,
    string Password,
    OrganizationRole? Role,
    string OrganizationName);
