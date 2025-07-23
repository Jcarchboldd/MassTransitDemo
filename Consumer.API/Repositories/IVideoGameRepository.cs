using Consumer.API.Models;

namespace Consumer.API.Repositories;

public interface IVideoGameRepository
{
    Task AddVideoGame(VideoGame videoGame);
}