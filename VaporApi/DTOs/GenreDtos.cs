namespace VaporApi.DTOs;

public record CreateGenreRequest(string Name, string Description);
public record UpdateGenreRequest(string Name, string Description);
public record GenreResponse(int Id, string Name, string Description);