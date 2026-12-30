using System.Text.Json.Serialization;

namespace SkillBridge.Application.Features.Authentication.DTOs;

[JsonConverter(typeof(JsonStringEnumConverter<OrganizationRole>))]
public enum OrganizationRole
{
    Employer,
    Mentor
}
