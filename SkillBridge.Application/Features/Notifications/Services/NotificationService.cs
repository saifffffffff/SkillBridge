using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Notifications.DTOs;
using SkillBridge.Domain.Entities.Notifications;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Application.Features.Notifications.Services;

public class NotificationService(
    INotificationRepository notifications,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<List<NotificationResponse>>> GetMineAsync()
    {
        var mine = await notifications.GetByUserIdAsync(currentUser.UserId);

        return mine.Select(ToResponse).ToList();
    }

    public async Task<Result<NotificationResponse>> MarkAsReadAsync(int id)
    {
        var notification = await notifications.GetByIdAsync(id);
        if (notification is null || notification.UserId != currentUser.UserId)
        {
            return Error.NotFound("Notification", id.ToString());
        }

        notification.IsRead = true;
        await unitOfWork.SaveChangesAsync();

        return ToResponse(notification);
    }

    private static NotificationResponse ToResponse(Notification notification)
    {
        return new NotificationResponse(notification.Id, notification.Message, notification.IsRead, notification.CreatedAt);
    }
}
