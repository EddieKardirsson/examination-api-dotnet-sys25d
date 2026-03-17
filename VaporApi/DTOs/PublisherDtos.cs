namespace VaporApi.DTOs;

public record CreatePublisherRequest(string Name, string Country);
public record UpdatePublisherRequest(string Name, string Country);
public record GetPublisherResponse(int Id, string Name, string Country, int GameCount);
public record GetPublishersListItemResponse(int Id, string Name, string Country, int GameCount);