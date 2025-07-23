
namespace Notification.API.Notification;

public class NotificationService(HttpClient httpClient) : INotificationService
{
    public async Task SendNotificationAsync(string title, string message, int priority)
    {
        var content = new MultipartFormDataContent
        {
            { new StringContent(title), "title" },
            { new StringContent(message), "message"},
            { new StringContent(priority.ToString()), "priority" }
        };

        var response = await httpClient.PostAsync($"http://localhost/message?token=AVyTbTF3JYT5Vy0", content);
        response.EnsureSuccessStatusCode();
    }
}