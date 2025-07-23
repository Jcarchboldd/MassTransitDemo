using Common.Message.Contracts;
using MassTransit;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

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

app.Run();
