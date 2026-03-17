namespace VaporApi.DTOs;

public record CreatePublisherRequest(string Name, string Country);
public record UpdatePublisherRequest(string Name, string Country);
public record PublisherResponse(int Id, string Name, string Country, int GameCount);