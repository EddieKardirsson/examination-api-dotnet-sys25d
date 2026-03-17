using VaporApi.DTOs;

namespace VaporApi.Services.Interfaces;

public interface IGenreService
{
    Task<List<GenreResponse>> GetAllAsync();
    Task<GenreResponse> GetByIdAsync(int id);
    Task<GenreResponse> CreateAsync(CreateGenreRequest genre);
    Task<GenreResponse> UpdateAsync(int id, UpdateGenreRequest genre);
    Task DeleteAsync(int id);
}