using System.Security.Claims;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Common.Authorization;

namespace SkillBridge.Api.Identity;

public class CurrentUser(
    IHttpContextAccessor httpContextAccessor,
    IStudentRepository students,
    IOrganizationMemberRepository organizationMembers) : ICurrentUser
{
    private bool _studentIdLoaded;
    private int? _studentId;
    private bool _coordinatorIdLoaded;
    private int? _coordinatorId;
    private bool _organizationMemberIdLoaded;
    private int? _organizationMemberId;

    public int? UserId
    {
        get
        {
            var user = httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier) ?? user?.FindFirstValue("sub");

            return int.TryParse(value, out var userId) ? userId : null;
        }
    }

    public int? StudentId => _studentId;
    public int? CoordinatorId => _coordinatorId;
    public int? OrganizationMemberId => _organizationMemberId;

    public async Task<int?> GetStudentIdAsync(CancellationToken cancellationToken = default)
    {
        if (_studentIdLoaded)
        {
            return _studentId;
        }

        if (UserId is not int userId)
        {
            return null;
        }

        var student = await students.GetByIdAsync(userId, cancellationToken);
        _studentId = student?.UserId;
        _studentIdLoaded = true;

        return _studentId;
    }

    public Task<int?> GetCoordinatorIdAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_coordinatorIdLoaded)
        {
            return Task.FromResult(_coordinatorId);
        }

        var user = httpContextAccessor.HttpContext?.User;
        var isCoordinator = user is not null &&
            (user.IsInRole(Roles.Coordinator) || user.HasClaim("role", Roles.Coordinator));

        _coordinatorId = isCoordinator ? UserId : null;
        _coordinatorIdLoaded = true;

        return Task.FromResult(_coordinatorId);
    }

    public async Task<int?> GetOrganizationMemberIdAsync(CancellationToken cancellationToken = default)
    {
        if (_organizationMemberIdLoaded)
        {
            return _organizationMemberId;
        }

        if (UserId is not int userId)
        {
            return null;
        }

        var member = await organizationMembers.GetByUserIdAsync(userId, cancellationToken);
        _organizationMemberId = member?.UserId;
        _organizationMemberIdLoaded = true;

        return _organizationMemberId;
    }
}
