namespace VaporApi.DTOs;

public record CreateDeveloperRequest(string Name, string Country);
public record UpdateDeveloperRequest(string Name, string Country);
public record GetDeveloperResponse(int Id, string Name, string Country, int GameCount);
public record GetDevelopersListItemResponse(int Id, string Name, string Country, int GameCount);