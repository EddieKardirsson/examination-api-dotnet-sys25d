using VaporApi.DTOs;
using VaporApi.Services.Interfaces;

namespace VaporApi.Endpoints;

public static class DeveloperEndpoints
{
    private const string Route = "/api/developers";
    private const string Name = "GetDeveloperById";
    private const string Tag = "Developers";
    
    public static IEndpointRouteBuilder MapDeveloperEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route)
            .WithTags(Tag);

        group.MapGet("/", async (IDeveloperService developerService) =>
        {
            var developers = await developerService.GetAllAsync();
            return Results.Ok(developers);
        });

        group.MapGet("/{id:int}", async (int id, IDeveloperService developerService) =>
        {
            var developer = await developerService.GetByIdAsync(id);
            return Results.Ok(developer);
        })
        .WithName(Name);

        group.MapPost("/", async (CreateDeveloperRequest request, IDeveloperService developerService) =>
        {
            var createdDeveloper = await developerService.CreateAsync(request);
            return Results.CreatedAtRoute(Name, new { id = createdDeveloper.Id }, createdDeveloper);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapPut("/{id:int}", async (int id, UpdateDeveloperRequest request, IDeveloperService developerService) =>
        {
            var updatedDeveloper = await developerService.UpdateAsync(id, request);
            return Results.Ok(updatedDeveloper);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapDelete("/{id:int}", async (int id, IDeveloperService developerService) =>
        {
            await developerService.DeleteAsync(id);
            return Results.NoContent();
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        return app;
    }
}