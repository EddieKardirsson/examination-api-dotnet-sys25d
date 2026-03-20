using VaporApi.DTOs;
using VaporApi.Services.Interfaces;

namespace VaporApi.Endpoints;

public static class GenreEndpoints
{
    private const string Route = "/api/genres";
    private const string Name = "GetGenreById";
    private const string Tag = "Genres";

    public static IEndpointRouteBuilder MapGenreEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route)
            .WithTags(Tag);

        group.MapGet("/", async (IGenreService genreService) =>
        {
            var genres = await genreService.GetAllAsync();
            return Results.Ok(genres);
        });
        
        group.MapGet("/{id:int}", async (int id, IGenreService genreService) =>
        {
            var genre = await genreService.GetByIdAsync(id);
            return Results.Ok(genre);
        })
        .WithName(Name);

        group.MapPost("/", async (CreateGenreRequest request, IGenreService genreService) =>
        {
            var createdGenre = await genreService.CreateAsync(request);
            return Results.CreatedAtRoute(Name, new { id = createdGenre.Id }, createdGenre);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapPut("/{id:int}", async (int id, UpdateGenreRequest request, IGenreService genreService) =>
        {
            var updatedGenre = await genreService.UpdateAsync(id, request);
            return Results.Ok(updatedGenre);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));
        
        group.MapDelete("/{id:int}", async (int id, IGenreService genreService) =>
        {
            await genreService.DeleteAsync(id);
            return Results.NoContent();
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        return app;
    }
}