using System.Text.Json;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using VaporApi.Data;
using VaporApi.Data.Seed;
using VaporApi.Endpoints;
using VaporApi.Middleware;
using VaporApi.Services.Implementations;
using VaporApi.Services.Interfaces;

namespace VaporApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        );
        
        var connectionString = LoadConnectionString();

        builder.Services.AddDbContext<VaporDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
            options.UseSnakeCaseNamingConvention();
        });
        
        builder.Services.AddScoped<IGenreService, GenreService>();
        builder.Services.AddScoped<IDeveloperService, DeveloperService>();
        builder.Services.AddScoped<IPublisherService, PublisherService>();
        builder.Services.AddScoped<IGameService, GameService>();

        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }
        
        app.UseMiddleware<GlobalExceptionMiddleware>();

        app.UseHttpsRedirection();

        app.UseAuthorization();
        
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<VaporDbContext>();
            dbContext.SeedAsync().Wait();
        }

        // TODO: Add endpoints mapping here
        app.MapGenreEndpoints()
        .MapDeveloperEndpoints()
        .MapPublisherEndpoints()
        .MapGameEndpoints();
        
        app.Run();
    }
    
    private static string LoadConnectionString()
    {
        const string path = "EnvironmentVariables.env";
        Env.Load(path);
        
        var userName = Env.GetString("DB_USERNAME");
        var password = Env.GetString("DB_PASSWORD");
        
        if(userName == null || password == null)
        {
            // Ensure that the environment variables are set to the variables used for the connection string
            Env.TraversePath().Load(path);
            userName = Env.GetString("DB_USERNAME");
            password = Env.GetString("DB_PASSWORD");
        }
        
        return $"Host=localhost;Port=5432;Database=vapor_db;Username={userName};Password={password};";
    }
}