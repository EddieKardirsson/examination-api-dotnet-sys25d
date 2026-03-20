using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using VaporApi.DTOs;
using VaporApi.Tests.TestHelpers;

namespace VaporApi.Tests.Integration;

public class AuthAndAuthorizationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    
    public AuthAndAuthorizationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task RetrieveAllGames_WithoutToken_ShouldReturnSuccess()
    {
        var response = await _client.GetAsync("/api/games");
        var responseMessage = response.EnsureSuccessStatusCode();
        
        var games = await responseMessage.Content.ReadFromJsonAsync<List<GameListItemResponse>>();
        Assert.NotNull(games);
        Assert.NotEmpty(games);
    }
    
    [Fact]
    public async Task DeleteGame_WithAdminTokenAndMissingGame_ShouldReturnNotFound()
    {
        var loginRequest = new LoginRequest("admin@vapor.local", "Admin123!");
        
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(loginResult);
        Assert.False(string.IsNullOrEmpty(loginResult.Token));
        
        _client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("bearer", loginResult.Token);
        
        var deleteResponse = await _client.DeleteAsync("/api/games/999");
        
        Assert.Equal(HttpStatusCode.NotFound, deleteResponse.StatusCode);
    }
}