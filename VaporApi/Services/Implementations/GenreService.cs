using Microsoft.EntityFrameworkCore;
using VaporApi.Common.Exceptions;
using VaporApi.Data;
using VaporApi.Data.Entities;
using VaporApi.DTOs;
using VaporApi.Services.Interfaces;

namespace VaporApi.Services.Implementations;

public class GenreService : IGenreService
{
    private readonly VaporDbContext _dbContext;
    
    public GenreService(VaporDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    #region CrudMethods
    
    public async Task<List<GenreResponse>> GetAllAsync()
    {
        var genres = await _dbContext.Genres
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(MapGenreToResponse())
            .ToListAsync();
        
        return genres.Count == 0 ? throw new NotFoundException($"No genres found") : genres;
    }

    public async Task<GenreResponse> GetByIdAsync(int id)
    {
        var genre = await _dbContext.Genres
            .AsNoTracking()
            .Where(g => g.Id == id)
            .Select(MapGenreToResponse())
            .FirstOrDefaultAsync();
        
        return genre ?? throw new NotFoundException($"Genre with ID '{id}' was not found");
    }

    public async Task<GenreResponse> CreateAsync(CreateGenreRequest genre)
    {
        ValidateRequest(genre.Name, genre.Description);
        
        var (normalizedGenre, normalizedNameToLower) = NormalizeData(genre);
        
        if (await _dbContext.Genres.AnyAsync(g => g.NameLowerCase.Trim() == normalizedNameToLower))
            ThrowIfGenreExists(normalizedGenre.Name);
        
        var newGenre = new Genre(normalizedGenre.Name, normalizedGenre.Description);
        
        _dbContext.Genres.Add(newGenre);
        await _dbContext.SaveChangesAsync();
        
        return MapGenreToResponse(newGenre);
    }

    public async Task<GenreResponse> UpdateAsync(int id, UpdateGenreRequest genre)
    {
        ValidateRequest(genre.Name, genre.Description);
        
        var existingGenre = await _dbContext.Genres.FirstOrDefaultAsync(g => g.Id == id);
        
        if (existingGenre == null)
            throw new NotFoundException($"Genre with id '{id}' not found");
        
        var (normalizedGenre, normalizedNameToLower) = NormalizeData(genre);
        
        if (await _dbContext.Genres.AnyAsync(g => g.NameLowerCase.Trim() == normalizedNameToLower && g.Id != id))
            ThrowIfGenreExists(normalizedGenre.Name);

        existingGenre.Name = normalizedGenre.Name;
        existingGenre.NameLowerCase = normalizedNameToLower;
        existingGenre.Description = normalizedGenre.Description;
        
        await _dbContext.SaveChangesAsync();
        
        return MapGenreToResponse(existingGenre);
    }

    public async Task DeleteAsync(int id)
    {
        var genre = await _dbContext.Genres.FindAsync(id);
        
        if (genre == null)
            throw new NotFoundException($"Genre with id '{id}' not found");
        
        var genreGames = await _dbContext.Games.AsNoTracking().AnyAsync(g => g.GenreId == id);
        
        if (genreGames)
            throw new ConflictException($"Genre '{genre.Name}' with id '{id}' cannot be deleted as it is referenced by one or more games");
        
        _dbContext.Genres.Remove(genre);
        await _dbContext.SaveChangesAsync();
    }
    
    #endregion
    
    #region Helpers
    
    private static System.Linq.Expressions.Expression<Func<Genre, GenreResponse>> MapGenreToResponse()
    {
        return genre => new GenreResponse(
            Id: genre.Id,
            Name: genre.Name,
            Description: genre.Description
        );
    }
    
    private static GenreResponse MapGenreToResponse(Genre genre)
    {
        return new GenreResponse(
            Id: genre.Id,
            Name: genre.Name,
            Description: genre.Description
        );
    }
    
    private static (CreateGenreRequest, string) NormalizeData(CreateGenreRequest request)
    {
        return (new CreateGenreRequest(
            Name: request.Name.Trim(),
            Description: request.Description.Trim()),
            request.Name.Trim().ToLowerInvariant());
    }
    
    private static (UpdateGenreRequest, string) NormalizeData(UpdateGenreRequest request)
    {
        return (new UpdateGenreRequest(
            Name: request.Name.Trim(),
            Description: request.Description.Trim()),
            request.Name.Trim().ToLowerInvariant());
    }
    
    private static void ValidateRequest(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
            throw new BadRequestException("Name and/or description cannot be empty");
    }
    
    private static void ThrowIfGenreExists(string name) => 
        throw new ConflictException($"Genre with name '{name}' already exists");
    
    #endregion
}