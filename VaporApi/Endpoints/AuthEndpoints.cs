using VaporApi.DTOs;
using VaporApi.Services.Interfaces;

namespace VaporApi.Endpoints;

public static class AuthEndpoints
{
    private const string Route = "/api/auth";
    private const string Tag = "Auth";

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route)
            .WithTags(Tag);

        group.MapPost("/login", async (LoginRequest request, IAuthService authService) =>
        {
            var response = await authService.LoginAsync(request);
            return Results.Ok(response);
        });

        return app;
    }
}