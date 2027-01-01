namespace SkillBridge.Application.Features.Notifications.DTOs;

public record NotificationResponse(int Id, string Message, bool IsRead, DateTime CreatedAt);
