using VaporApi.Common.Exceptions;
using VaporApi.Data.Entities;
using VaporApi.DTOs;
using VaporApi.Services.Implementations;
using VaporApi.Tests.TestHelpers;

namespace VaporApi.Tests.Unit;

public class GameServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldThrowBadRequestException_WhenTitleIsEmpty()
    {
        await using var dbContext = TestDbContextFactory.Create();

        var developer = new Developer("Test Developer", "Sweden");
        var publisher = new Publisher("Test Publisher", "Sweden");
        var genre = new Genre("Test Genre", "Test Description");

        dbContext.Developers.Add(developer);
        dbContext.Publishers.Add(publisher);
        dbContext.Genres.Add(genre);
        await dbContext.SaveChangesAsync();

        var service = new GameService(dbContext);

        var request = new CreateGameRequest(
            "",
            "Valid description",
            new DateOnly(2024, 1, 1),
            59.99m,
            developer.Id,
            publisher.Id,
            genre.Id);

        await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(request));
    }
    
    [Fact]
    public async Task CreateAsync_ShouldThrowNotFoundException_WhenRelatedEntitiesDoNotExist()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var service = new GameService(dbContext);

        var request = new CreateGameRequest(
            "Test Game",
            "Valid description",
            new DateOnly(2024, 1, 1),
            59.99m,
            999,
            888,
            777);

        await Assert.ThrowsAsync<NotFoundException>(() => service.CreateAsync(request));
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenGameDoesNotExist()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var service = new GameService(dbContext);
        
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(999));
    }

    [Fact]
    public async Task SearchByTitleAsync_ShouldReturnEmptyList_WhenNoGamesMatch()
    {
        await using var dbContext = TestDbContextFactory.Create();
        var service = new GameService(dbContext);
        
        var result = await service.SearchByTitleAsync("Goat Simulator 2"); // a REAL non-existent game(!)
        Assert.Empty(result);
    }
}