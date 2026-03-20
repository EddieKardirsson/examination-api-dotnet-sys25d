using VaporApi.DTOs;
using VaporApi.Services.Interfaces;

namespace VaporApi.Endpoints;

public static class PublisherEndpoints
{
    private const string Route = "/api/publishers";
    private const string Name = "GetPublisherById";
    private const string Tag = "Publishers";

    public static IEndpointRouteBuilder MapPublisherEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route)
            .WithTags(Tag);

        group.MapGet("/", async (IPublisherService publisherService) =>
        {
            var publishers = await publisherService.GetAllAsync();
            return Results.Ok(publishers);
        });

        group.MapGet("/{id:int}", async (int id, IPublisherService publisherService) =>
        {
            var publisher = await publisherService.GetByIdAsync(id);
            return Results.Ok(publisher);
        })
        .WithName(Name);

        group.MapPost("/", async (CreatePublisherRequest request, IPublisherService publisherService) =>
        {
            var createdPublisher = await publisherService.CreateAsync(request);
            return Results.CreatedAtRoute(Name, new { id = createdPublisher.Id }, createdPublisher);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapPut("/{id:int}", async (int id, UpdatePublisherRequest request, IPublisherService publisherService) =>
        {
            var updatedPublisher = await publisherService.UpdateAsync(id, request);
            return Results.Ok(updatedPublisher);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapDelete("/{id:int}", async (int id, IPublisherService publisherService) =>
        {
            await publisherService.DeleteAsync(id);
            return Results.NoContent();
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        return app;
    }
}
