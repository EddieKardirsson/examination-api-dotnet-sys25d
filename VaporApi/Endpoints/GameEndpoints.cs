using VaporApi.DTOs;
using VaporApi.Services.Interfaces;

namespace VaporApi.Endpoints;
 
public static class GameEndpoints
{
    private const string Route = "/api/games";
    private const string Name = "GetGameById";
    private const string Tag = "Games";
    
    private static readonly string[] SearchRoutes = [
        "/search/title/{title}",
        "/search/genre/{genre}",
        "/search/developer/{developer}",
        "/search/publisher/{publisher}"
    ];

    public static IEndpointRouteBuilder MapGameEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route)
            .WithTags(Tag);

        group.MapGet("/", async (IGameService gameService) =>
        {
            var games = await gameService.GetAllAsync();
            return Results.Ok(games);
        });

        group.MapGet("/{id:int}", async (int id, IGameService gameService) =>
            {
                var game = await gameService.GetByIdAsync(id);
                return Results.Ok(game);
            })
            .WithName(Name);

        group.MapPost("/", async (CreateGameRequest request, IGameService gameService) =>
        {
            var createdGame = await gameService.CreateAsync(request);
            return Results.CreatedAtRoute(Name, new { id = createdGame.Id }, createdGame);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapPut("/{id:int}", async (int id, UpdateGameRequest request, IGameService gameService) =>
        {
            var updatedGame = await gameService.UpdateAsync(id, request);
            return Results.Ok(updatedGame);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapDelete("/{id:int}", async (int id, IGameService gameService) =>
        {
            await gameService.DeleteAsync(id);
            return Results.NoContent();
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapGet(SearchRoutes[0], async (string title, IGameService gameService) =>
        {
            var games = await gameService.SearchByTitleAsync(title);
            return Results.Ok(games);
        });
        
        group.MapGet(SearchRoutes[1], async (string genre, IGameService gameService) =>
        {
            var games = await gameService.SearchByGenreAsync(genre);
            return Results.Ok(games);
        });

        group.MapGet(SearchRoutes[2], async (string developer, IGameService gameService) =>
        {
            var games = await gameService.SearchByDeveloperAsync(developer);
            return Results.Ok(games);
        });

        group.MapGet(SearchRoutes[3], async (string publisher, IGameService gameService) =>
        {
            var games = await gameService.SearchByPublisherAsync(publisher);
            return Results.Ok(games);
        });
        
        return app;
    }
}