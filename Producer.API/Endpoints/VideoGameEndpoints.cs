using Common.Message.Contracts;
using MassTransit;
using Microsoft.AspNetCore.Mvc;

namespace Producer.API.Endpoints;

public static class VideoGameEndpoints
{
    public static void MapVideoGameEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/send", async ([FromBody]IntegrationMessage message, ISendEndpointProvider sendEndpointProvider) =>
        {
            var endpointConsumer = await sendEndpointProvider.GetSendEndpoint(new Uri("queue:my-queue"));
            var endpointNotification = await sendEndpointProvider.GetSendEndpoint(new Uri("queue:my-notification-queue"));

            await endpointConsumer.Send(message);

            var notificationMessage = new NotificationMessage
            {
                Message = $"[NOTIFICATION] Created game: {message.Name}"
            };

            await endpointNotification.Send(notificationMessage);

            return Results.Ok(new { Status = "Message sent", Content = $"Video game: {message.Name}" });
        })
        .WithName("sendMessage");
    }
}