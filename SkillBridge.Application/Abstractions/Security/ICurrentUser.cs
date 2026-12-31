namespace SkillBridge.Application.Abstractions.Security;

public interface ICurrentUser
{
    int? UserId { get; }
    int? StudentId { get; }
    int? CoordinatorId { get; }
    int? OrganizationMemberId { get; }

    Task<int?> GetStudentIdAsync(CancellationToken cancellationToken = default);
    Task<int?> GetCoordinatorIdAsync(CancellationToken cancellationToken = default);
    Task<int?> GetOrganizationMemberIdAsync(CancellationToken cancellationToken = default);
}
