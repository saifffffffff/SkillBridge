using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Domain.Entities.Notifications;

namespace SkillBridge.Infrastructure.Data.Repositories;

public class NotificationRepository(AppDbContext context) : GenericRepository<Notification>(context), INotificationRepository
{
    public async Task SendAsync(int userId, string message)
    {
        await AddAsync(new Notification { UserId = userId, Message = message, CreatedAt = DateTime.UtcNow });
    }

    public async Task<List<Notification>> GetByUserIdAsync(int userId)
    {
        return await DbSet
            .AsNoTracking()
            .Where(notification => notification.UserId == userId)
            .OrderByDescending(notification => notification.CreatedAt)
            .ToListAsync();
    }
}
