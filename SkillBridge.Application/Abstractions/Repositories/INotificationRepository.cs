using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface INotificationRepository : IGenericRepository<Notification>
{
    /// <summary>Adds a notification. It is saved together with the other changes of the request.</summary>
    Task SendAsync(int userId, string message);

    Task<List<Notification>> GetByUserIdAsync(int userId);
}
