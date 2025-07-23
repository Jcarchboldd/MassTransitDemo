
using Consumer.API.Data;
using Consumer.API.Models;

namespace Consumer.API.Repositories;

public class videoGameRepository(VideoGameDbContext context) : IVideoGameRepository
{
    public async Task AddVideoGame(VideoGame videoGame)
    {
        await context.VideoGames.AddAsync(videoGame);
        await context.SaveChangesAsync();
    }
}