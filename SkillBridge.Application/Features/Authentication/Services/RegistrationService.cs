using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Common;
using SkillBridge.Application.Features.Authentication.DTOs;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Application.Features.Authentication.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IUserRepository _users;
    private readonly IStudentRepository _students;
    private readonly IOrganizationMemberRepository _organizationMembers;
    private readonly IPasswordService _passwords;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrationService(
        IUserRepository users,
        IStudentRepository students,
        IOrganizationMemberRepository organizationMembers,
        IPasswordService passwords,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _students = students;
        _organizationMembers = organizationMembers;
        _passwords = passwords;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegisterResult> RegisterStudentAsync(RegisterStudentRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim();
        var universityNumber = request.UniversityNumber.Trim();

        if (await _users.ExistsByAsync(user => user.Email == email, cancellationToken))
        {
            return new RegisterResult(null, "This email is already registered.");
        }

        if (await _students.ExistsByAsync(student => student.UniversityNumber == universityNumber, cancellationToken))
        {
            return new RegisterResult(null, "This university number is already registered.");
        }

        var user = CreateUser(request.FullName, email, request.Password, UserRole.Student);
        var student = new Student
        {
            User = user,
            UniversityNumber = universityNumber,
            Major = request.Major?.Trim()
        };

        await _users.AddAsync(user, cancellationToken);
        await _students.AddAsync(student, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RegisterResult(new RegisterResponse(user.Id, user.FullName, user.Email, AppRoles.Student), null);
    }

    public async Task<RegisterResult> RegisterOrganizationMemberAsync(RegisterOrganizationMemberRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim();

        if (await _users.ExistsByAsync(user => user.Email == email, cancellationToken))
        {
            return new RegisterResult(null, "This email is already registered.");
        }

        var user = CreateUser(request.FullName, email, request.Password, UserRole.OrganizationMember);
        var member = new OrganizationMember
        {
            User = user,
            // Always a new organization: typing a company's name must not give access to it.
            Organization = new Organization { Name = request.OrganizationName.Trim() },
            CanEmploy = request.Role == OrganizationRole.Employer,
            CanMentor = request.Role == OrganizationRole.Mentor
        };

        await _users.AddAsync(user, cancellationToken);
        await _organizationMembers.AddAsync(member, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RegisterResult(new RegisterResponse(user.Id, user.FullName, user.Email, AppRoles.For(user)), null);
    }

    private User CreateUser(string fullName, string email, string password, UserRole role)
    {
        var user = new User
        {
            FullName = fullName.Trim(),
            Email = email,
            Role = role,
            Status = AccountStatus.Active
        };
        user.PasswordHash = _passwords.Hash(user, password);

        return user;
    }
}
