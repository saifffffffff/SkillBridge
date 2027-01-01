namespace SkillBridge.Application.Abstractions.Security;

/// <summary>The logged-in user, read from the token.</summary>
public interface ICurrentUser
{
    int UserId { get; }
    bool IsCoordinator { get; }
}
