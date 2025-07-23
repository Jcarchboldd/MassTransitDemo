using Consumer.API.Data;
using Consumer.API.EventHandler;
using Consumer.API.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<VideoGameDbContext>(options => options.UseNpgsql("Host=localhost;Port=5432;Database=videogamedb;Username=myuser;Password=mypassword"));

builder.Services.AddOpenApi();
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<EventConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ReceiveEndpoint("my-queue", e =>
        {
            e.ConfigureConsumer<EventConsumer>(context);
        });
    });

});

builder.Services.AddScoped<IVideoGameRepository, videoGameRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();

