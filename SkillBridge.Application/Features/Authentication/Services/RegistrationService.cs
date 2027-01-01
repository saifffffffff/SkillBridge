using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Enums;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Application.Features.Authentication.Services;

public class RegistrationService(
    IUserRepository users,
    IOrganizationMemberRepository organizationMembers,
    IPasswordService passwords,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<RegisterResponse>> RegisterOrganizationMemberAsync(RegisterOrganizationMemberRequest request)
    {
        var email = request.Email.Trim();

        if (await users.ExistsByAsync(user => user.Email == email))
        {
            return Error.ValueAlreadyExists("Email", email);
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            Role = UserRole.OrganizationMember,
            Status = AccountStatus.Active
        };
        user.PasswordHash = passwords.Hash(user, request.Password);

        var member = new OrganizationMember
        {
            User = user,
            // Always a new organization: typing a company's name must not give access to it.
            Organization = new Organization { Name = request.OrganizationName.Trim() },
            CanEmploy = request.Role == OrganizationRole.Employer,
            CanMentor = request.Role == OrganizationRole.Mentor
        };

        await users.AddAsync(user);
        await organizationMembers.AddAsync(member);
        await unitOfWork.SaveChangesAsync();

        return new RegisterResponse(user.Id, user.FullName, user.Email, user.Role.ToString());
    }
}
