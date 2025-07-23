using Common.Message.Contracts;
using MassTransit;
using Notification.API.Notification;

namespace Notification.API.EventHandler;

public class EventConsumer(ILogger<EventConsumer> logger, INotificationService notificationService) : IConsumer<NotificationMessage>
{
    public async Task Consume(ConsumeContext<NotificationMessage> context)
    {
        logger.LogInformation($"[RECEIVED MESSAGE]: {context.Message.Message}");
        await notificationService.SendNotificationAsync("Game Created", context.Message.Message, 5);
        logger.LogInformation($"[PUSHED MESSAGE]: {context.Message.Message}");
    }
}