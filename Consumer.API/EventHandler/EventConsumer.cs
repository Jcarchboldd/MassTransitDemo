using Common.Message.Contracts;
using Consumer.API.Models;
using Consumer.API.Repositories;
using MassTransit;

namespace Consumer.API.EventHandler;

public class EventConsumer(IVideoGameRepository videoGameRepository, ILogger<EventConsumer> logger) : IConsumer<IntegrationMessage>
{
    public async Task Consume(ConsumeContext<IntegrationMessage> context)
    {
        logger.LogInformation($"Received video game: {context.Message.Name}");

        var videoGame = new VideoGame
        {
            Name = context.Message.Name,
            Genre = context.Message.Genre,
            Price = context.Message.Price
        };

        await videoGameRepository.AddVideoGame(videoGame);

        logger.LogInformation($"Stored video game: {context.Message.Name} with Id: {videoGame.Id}");

    }
}

