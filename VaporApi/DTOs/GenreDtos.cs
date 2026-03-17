namespace VaporApi.DTOs;

public record CreateGenreRequest(string Name, string Description);
public record UpdateGenreRequest(string Name, string Description);
public record GetGenreResponse(int Id, string Name, string Description);
public record GetGenresListItemResponse(int Id, string Name, string Description);