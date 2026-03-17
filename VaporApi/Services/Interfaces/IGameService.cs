using VaporApi.DTOs;

namespace VaporApi.Services.Interfaces;

public interface IGameService 
{
    Task<List<GameListItemResponse>> GetAllAsync();
    Task<GameResponse> GetByIdAsync(int id);
    Task<GameResponse> CreateAsync(CreateGameRequest game);
    Task<GameResponse> UpdateAsync(int id, UpdateGameRequest game);
    Task DeleteAsync(int id);
    
    Task<List<GameListItemResponse>> SearchByTitleAsync(string title);
    Task<List<GameListItemResponse>> SearchByGenreAsync(string genre);
    Task<List<GameListItemResponse>> SearchByDeveloperAsync(string developer);
    Task<List<GameListItemResponse>> SearchByPublisherAsync(string publisher);
}