using Microsoft.EntityFrameworkCore;
using VaporApi.Common.Exceptions;
using VaporApi.Data;
using VaporApi.Data.Entities;
using VaporApi.DTOs;
using VaporApi.Services.Interfaces;

namespace VaporApi.Services.Implementations;

public class GameService : IGameService
{
    private readonly VaporDbContext _dbContext;

    public GameService(VaporDbContext dbContext)
    {
        _dbContext = dbContext;  
    }
    
    #region CrudMethods
    
    public async Task<List<GameListItemResponse>> GetAllAsync()
    {
        var games = await _dbContext.Games
            .AsNoTracking()
            .OrderBy(g => g.Title)
            .Select(MapGameToListItemResponse())
            .ToListAsync();
        
        return games.Count == 0 ? throw new NotFoundException("No games found") : games;
    }

    public async Task<GameResponse> GetByIdAsync(int id)
    {
        var game = await _dbContext.Games
            .AsNoTracking()
            .Where(g => g.Id == id)
            .Select(MapGameToResponse())
            .FirstOrDefaultAsync();
        
        return game ?? throw new NotFoundException($"Game with id '{id}' not found");
    }

    public async Task<GameResponse> CreateAsync(CreateGameRequest game)
    {
        ValidateRequest(game.Title, game.Description, game.Price);
        
        var (normalizedGame, _) = NormalizeData(game);
        
        _ = await EnsureRelatedEntitiesExistAsync(normalizedGame);
        
        var newGame = new Game(
            normalizedGame.Title, 
            normalizedGame.Description, 
            normalizedGame.ReleaseDate, 
            normalizedGame.Price, 
            normalizedGame.DeveloperId, 
            normalizedGame.PublisherId, 
            normalizedGame.GenreId);
        
        _dbContext.Games.Add(newGame);
        await _dbContext.SaveChangesAsync();
        
        return await MapGameToResponseAsync(newGame);
    }

    public async Task<GameResponse> UpdateAsync(int id, UpdateGameRequest game)
    {
        ValidateRequest(game.Title, game.Description, game.Price);
        
        var existingGame = await _dbContext.Games.FirstOrDefaultAsync(g => g.Id == id);
        if (existingGame == null)
            throw new NotFoundException($"Game with id '{id}' not found");
        
        var (normalizedGameRequest, normalizedGameRequestLowerCase) = NormalizeData(game);
        
        _ = await EnsureRelatedEntitiesExistAsync(normalizedGameRequest);
        
        existingGame.Title = normalizedGameRequest.Title;
        existingGame.TitleLowerCase = normalizedGameRequestLowerCase;
        existingGame.Description = normalizedGameRequest.Description;
        existingGame.ReleaseDate = normalizedGameRequest.ReleaseDate;
        existingGame.Price = normalizedGameRequest.Price;
        existingGame.DeveloperId = normalizedGameRequest.DeveloperId;
        existingGame.PublisherId = normalizedGameRequest.PublisherId;
        existingGame.GenreId = normalizedGameRequest.GenreId;
        
        await _dbContext.SaveChangesAsync();
        
        return await MapGameToResponseAsync(existingGame);
    }

    public async Task DeleteAsync(int id)
    {
        var game = await _dbContext.Games.FindAsync(id);
        
        if (game == null)
            throw new NotFoundException($"Game with id '{id}' not found");
        
        _dbContext.Games.Remove(game);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<List<GameListItemResponse>> SearchByTitleAsync(string title)
    {
        ValidateSearchQuery(title);
        
        var normalizedTitle = title.Trim().ToLowerInvariant();
        
        var games = await _dbContext.Games
            .AsNoTracking()
            .Where(g => g.TitleLowerCase.Contains(normalizedTitle))
            .OrderBy(g => g.Title)
            .Select(MapGameToListItemResponse())
            .ToListAsync();

        return games; // returning an empty list if no games are found
    }

    public async Task<List<GameListItemResponse>> SearchByGenreAsync(string genre)
    {
        ValidateSearchQuery(genre);
        
        var normalizedGenre = genre.Trim().ToLowerInvariant();
        
        var games = await _dbContext.Games
            .AsNoTracking()
            .Where(g => g.Genre.NameLowerCase.Contains(normalizedGenre))
            .OrderBy(g => g.Title)
            .Select(MapGameToListItemResponse())
            .ToListAsync();
        
        return games;
    }

    public async Task<List<GameListItemResponse>> SearchByDeveloperAsync(string developer)
    {
        ValidateSearchQuery(developer);
        
        var normalizedDeveloper = developer.Trim().ToLowerInvariant();
        
        var games = await _dbContext.Games
            .AsNoTracking()
            .Where(g => g.Developer.NameLowerCase.Contains(normalizedDeveloper))
            .OrderBy(g => g.Title)
            .Select(MapGameToListItemResponse())
            .ToListAsync();
        
        return games;
    }

    public async Task<List<GameListItemResponse>> SearchByPublisherAsync(string publisher)
    {
        ValidateSearchQuery(publisher);
        
        var normalizedPublisher = publisher.Trim().ToLowerInvariant();
        
        var games = await _dbContext.Games
            .AsNoTracking()
            .Where(g => g.Publisher.NameLowerCase.Contains(normalizedPublisher))
            .OrderBy(g => g.Title)
            .Select(MapGameToListItemResponse())
            .ToListAsync();
        
        return games;
    }
    
    #endregion
    
    #region Helpers
    
    // For list GET request
    private static System.Linq.Expressions.Expression<Func<Game, GameListItemResponse>> MapGameToListItemResponse()
    {
        return game => new GameListItemResponse(
            Id: game.Id,
            Title: game.Title,
            ReleaseDate: game.ReleaseDate,
            Price: game.Price,
            DeveloperName: game.Developer.Name,
            PublisherName: game.Publisher.Name,
            GenreName: game.Genre.Name
        );
    }
    
    // For single GET request
    private static System.Linq.Expressions.Expression<Func<Game, GameResponse>> MapGameToResponse()
    {
        return game => new GameResponse(
            Id: game.Id,
            Title: game.Title,
            Description: game.Description,
            ReleaseDate: game.ReleaseDate,
            Price: game.Price,
            DeveloperId: game.DeveloperId,
            DeveloperName: game.Developer.Name,
            PublisherId: game.PublisherId,
            PublisherName: game.Publisher.Name,
            GenreId: game.GenreId,
            GenreName: game.Genre.Name
        );
    }
    
    // For CREATE and UPDATE requests - retrieves the newly created or updated game from the database with all related entities for mapping to GameResponse
    private async Task<GameResponse> MapGameToResponseAsync(Game game)
    {
        // This is run AFTER SaveChangesAsync() is called, so the newly created game or updated game is already in the database and can be retrieved with valid new/updated data
        var createdGame = await _dbContext.Games
            .AsNoTracking()
            .Where(g => g.Id == game.Id)
            .Select(MapGameToResponse())
            .FirstOrDefaultAsync();

        return createdGame ?? throw new BadRequestException($"Failed to map game with id '{game.Id}' to GameResponse");
    }
    
    // Normalize data for CREATE and UPDATE requests
    private static (T, string) NormalizeData<T>(T data)
    {
        if (data is CreateGameRequest createGame)
        {
            var normalizedCreateGame = createGame with
            {
                Title = createGame.Title.Trim(), 
                Description = createGame.Description.Trim()
            };
            
            // No need to return a normalized title in lowercase for CREATE requests as it is already trimmed and is set to lowercase in the entity constructor.
            // The lowercase version is only needed for UPDATE requests to ensure the entity's lowercase title is also updated.
            // Since duplicate titles are allowed for games unlike the name property of other entities, there will not be checking if the title already exists.
            return ((T)(object)normalizedCreateGame, string.Empty); 
        }

        if (data is UpdateGameRequest updateGame)
        {
            var normalizedUpdateGame = updateGame with
            {
                Title = updateGame.Title.Trim(), 
                Description = updateGame.Description.Trim()
            };
            
            var normalizedUpdateGameLowerCase = normalizedUpdateGame.Title.Trim().ToLowerInvariant();

            return ((T)(object)normalizedUpdateGame, normalizedUpdateGameLowerCase);
        }
        
        throw new ArgumentException($"Unsupported request type: {typeof(T).Name}", nameof(data));
    }

    // Validate input parameters for CREATE and UPDATE requests
    private static void ValidateRequest(string title, string description, decimal price)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(title))
            errors.Add("Title cannot be empty");

        if (string.IsNullOrWhiteSpace(description))
            errors.Add("Description cannot be empty");

        if (price < 0)
            errors.Add("Price cannot be negative");

        if (errors.Count > 0)
            throw new BadRequestException(string.Join("; ", errors));
    }
    
    // Validate input parameter for search query methods
    private static void ValidateSearchQuery(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new BadRequestException("Search query cannot be null or whitespace");
    }
    
    // Validate related entities exist for game creation and update
    private async Task<bool> EnsureRelatedEntitiesExistAsync<T>(T game)
    {
        if (game is CreateGameRequest createGame)
            return await ValidateRelatedEntitiesExistAsync(createGame.GenreId, createGame.DeveloperId, createGame.PublisherId);
        
        if (game is UpdateGameRequest updateGame)
            return await ValidateRelatedEntitiesExistAsync(updateGame.GenreId, updateGame.DeveloperId, updateGame.PublisherId);
        
        throw new ArgumentException($"Unsupported request type: {typeof(T).Name}", nameof(game));
    }

    private async Task<bool> ValidateRelatedEntitiesExistAsync(int genreId, int developerId, int publisherId)
    {
        var errorMessages = new List<string>();
        
        var genres = await ValidateGenreAsync(genreId);
        if (!genres)
            errorMessages.Add($"Genre with id '{genreId}' does not exist");
        
        var developers = await ValidateDeveloperAsync(developerId);
        if (!developers)
            errorMessages.Add($"Developer with id '{developerId}' does not exist");
        
        var publishers = await ValidatePublisherAsync(publisherId);
        if (!publishers)            
            errorMessages.Add($"Publisher with id '{publisherId}' does not exist");
        
        if (errorMessages.Count > 0)
            throw new NotFoundException(string.Join("; ", errorMessages));
        
        return true;
    }

    private async Task<bool> ValidateGenreAsync(int id)
    {
        var genre = await _dbContext.Genres
            .AsNoTracking()
            .AnyAsync(g => g.Id == id);
        
        return genre;
    }

    private async Task<bool> ValidateDeveloperAsync(int id)
    {
        var developers = await _dbContext.Developers
            .AsNoTracking()
            .AnyAsync(d => d.Id == id);
        
        return developers;
    }

    private async Task<bool> ValidatePublisherAsync(int id)
    {
        var publishers = await _dbContext.Publishers
            .AsNoTracking()
            .AnyAsync(p => p.Id == id);
        
        return publishers;
    }

    #endregion
}