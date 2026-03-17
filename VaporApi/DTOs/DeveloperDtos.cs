namespace VaporApi.DTOs;

public record CreateDeveloperRequest(string Name, string Country);
public record UpdateDeveloperRequest(string Name, string Country);
public record DeveloperResponse(int Id, string Name, string Country, int GameCount);