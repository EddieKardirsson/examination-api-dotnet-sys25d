namespace VaporApi.DTOs;

public record CreateGameRequest(
    string Title,
    string Description,
    DateOnly ReleaseDate,
    decimal Price,
    int DeveloperId,
    int PublisherId,
    int GenreId
    );

public record UpdateGameRequest(
    string Title,
    string Description,
    DateOnly ReleaseDate,
    decimal Price,
    int DeveloperId,
    int PublisherId,
    int GenreId
)
{
    public string TitleLowerCase { get; init; } = Title.ToLowerInvariant();
}
    
public record GameResponse(
    int Id,
    string Title,
    string Description,
    DateOnly ReleaseDate,
    decimal Price,
    int DeveloperId,
    string DeveloperName,
    int PublisherId,
    string PublisherName,
    int GenreId,
    string GenreName
    );

public record GameListItemResponse(
    int Id,
    string Title,
    DateOnly ReleaseDate,
    decimal Price,
    string DeveloperName,
    string PublisherName,
    string GenreName
    );