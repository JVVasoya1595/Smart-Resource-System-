using SmartResource.Models;

namespace SmartResource.Services;

public interface INotificationService
{
    Task CreateAsync(int userId, string message);
    Task<List<Notification>> GetUnreadAsync(int userId);
    Task MarkAllReadAsync(int userId);
    // NEW: Push real-time notification to connected browser tabs
    Task PushRealTimeAsync(int userId, string message);
}

