namespace Notification.API.Notification;

public interface INotificationService
{
    Task SendNotificationAsync(string title, string message, int priority);
}