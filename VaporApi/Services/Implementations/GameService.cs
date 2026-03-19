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
    // CRUD Methods
    
    public async Task<List<GameListItemResponse>> GetAllAsync()
    {
        var games = _dbContext.Games
            .AsNoTracking()
            .OrderBy(g => g.Title)
            .Select(MapGameToListItemResponse())
            .ToList();
        
        return games.Count == 0 ? throw new NotFoundException("No games found") : games;
    }

    public async Task<GameResponse> GetByIdAsync(int id)
    {
        var game = await _dbContext.Games
            .AsNoTracking()
            .Select(MapGameToResponse())
            .FirstOrDefaultAsync(g => g.Id == id);
        
        return game ?? throw new NotFoundException($"Game with id '{id}' not found");
    }

    public async Task<GameResponse> CreateAsync(CreateGameRequest game)
    {
        ValidateRequest(game.Title, game.Description, game.Price);
        
        var normalizedGame = NormalizeData(game);
        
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
        
        var normalizedGameRequest = NormalizeData(game);
        
        _ = await EnsureRelatedEntitiesExistAsync(normalizedGameRequest);
        
        existingGame.Title = normalizedGameRequest.Title;
        existingGame.TitleLowerCase = normalizedGameRequest.TitleLowerCase;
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
        throw new NotImplementedException();
    }

    public async Task<List<GameListItemResponse>> SearchByTitleAsync(string title)
    {
        throw new NotImplementedException();
    }

    public async Task<List<GameListItemResponse>> SearchByGenreAsync(string genre)
    {
        throw new NotImplementedException();
    }

    public async Task<List<GameListItemResponse>> SearchByDeveloperAsync(string developer)
    {
        throw new NotImplementedException();
    }

    public async Task<List<GameListItemResponse>> SearchByPublisherAsync(string publisher)
    {
        throw new NotImplementedException();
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
        // This is run AFTER SaveChangesAsync() is called, so the newly created game or updated game is already in the database and can be retrieved with all related entities for mapping to GameResponse
        var createdGame = await _dbContext.Games
            .AsNoTracking()
            .Select(MapGameToResponse())
            .FirstOrDefaultAsync(g => g.Id == game.Id);

        return createdGame ?? throw new BadRequestException($"Failed to map game with id '{game.Id}' to GameResponse");
    }
    
    // Normalize data for CREATE and UPDATE requests
    private static T NormalizeData<T>(T data)
    {
        if (data is CreateGameRequest createGame)
        {
            var normalizedCreateGame = createGame with
            {
                Title = createGame.Title.Trim(), 
                Description = createGame.Description.Trim()
            };

            return (T)(object)normalizedCreateGame;
        }

        if (data is UpdateGameRequest updateGame)
        {
            var normalizedUpdateGame = updateGame with
            {
                Title = updateGame.Title.Trim(), 
                TitleLowerCase = updateGame.Title.Trim().ToLowerInvariant(),
                Description = updateGame.Description.Trim()
            };

            return (T)(object)normalizedUpdateGame;
        }
        
        throw new ArgumentException($"Unsupported request type: {typeof(T).Name}", nameof(data));
    }

    // TODO: ValidateRequest(CreateGameRequest/UpdateGameRequest game) <-- for CreateAsync()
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
    
    // TODO: EnsureRelatedEntitiesExist(CreateGameRequest/UpdateGameRequest game) <-- for CreateAsync()
    private async Task<bool> EnsureRelatedEntitiesExistAsync<T>(T game)
    {
        var errorMessages = new List<string>();
        
        var (genres, 
            developers, 
            publishers) = await GatherGameReferencesAsync();
        
        if (game is CreateGameRequest createGame)
        {
            
            if (genres.All(g => g.Id != createGame.GenreId))
                errorMessages.Add($"Genre with id '{createGame.GenreId}' does not exist");
            
            if (developers.All(d => d.Id != createGame.DeveloperId))
                errorMessages.Add($"Developer with id '{createGame.DeveloperId}' does not exist");
            
            if (publishers.All(p => p.Id != createGame.PublisherId))
                errorMessages.Add($"Publisher with id '{createGame.PublisherId}' does not exist");
            
            if (errorMessages.Count > 0)
                throw new NotFoundException(string.Join("; ", errorMessages));
            
            return true;
        }
        
        if (game is UpdateGameRequest updateGame)
        {
            if (genres.All(g => g.Id != updateGame.GenreId))
                errorMessages.Add($"Genre with id '{updateGame.GenreId}' does not exist");
            
            if (developers.All(d => d.Id != updateGame.DeveloperId))
                errorMessages.Add($"Developer with id '{updateGame.DeveloperId}' does not exist");
            
            if (publishers.All(p => p.Id != updateGame.PublisherId))
                errorMessages.Add($"Publisher with id '{updateGame.PublisherId}' does not exist");
            
            if (errorMessages.Count > 0)
                throw new NotFoundException(string.Join("; ", errorMessages));
            
            return true;
        }
        
        throw new ArgumentException($"Unsupported request type: {typeof(T).Name}", nameof(game));
    }

    private async Task<(IEnumerable<GenreResponse> Genres, IEnumerable<DeveloperResponse> Developers, IEnumerable<PublisherResponse> Publishers)> 
        GatherGameReferencesAsync()
    {
        var genres = await _dbContext.Genres
            .AsNoTracking()
            .Select(g => new GenreResponse(
                Id: g.Id,
                Name: g.Name,
                Description: g.Description))
            .ToListAsync();
        
        var developers = await _dbContext.Developers    
            .AsNoTracking()
            .Select(d => new DeveloperResponse(
                Id: d.Id,
                Name: d.Name,
                Country: d.Country,
                GameCount: d.Games.Count))
            .ToListAsync();
        
        var publishers = await _dbContext.Publishers
            .AsNoTracking()
            .Select(p => new PublisherResponse(
                Id: p.Id,
                Name: p.Name,
                Country: p.Country,
                GameCount: p.Games.Count))
            .ToListAsync();
        
        return (genres, developers, publishers);
    }

    #endregion
}