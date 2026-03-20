using System.Text.Json;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using VaporApi.Data;
using VaporApi.Data.Seed;
using VaporApi.Endpoints;
using VaporApi.Middleware;
using VaporApi.Services.Implementations;
using VaporApi.Services.Interfaces;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using VaporApi.Data.Entities;

namespace VaporApi;

public class Program
{
    const string TestEnvironment = "Testing";
    
    public static void Main(string[] args)
    {
        var connectionString = LoadConnectionString();
        
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        );

        builder.Services.AddDbContext<VaporDbContext>(options =>
        {
            if(builder.Environment.IsEnvironment(TestEnvironment))
                options.UseInMemoryDatabase("vaporTestDb");
            else
                options.UseNpgsql(connectionString);
            
            options.UseSnakeCaseNamingConvention();
        });

    #region IdentityAndJWTConfiguration
        
        builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 8;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<VaporDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        
        var jwtIssuer = builder.Configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("JWT issuer is not configured.");

        var jwtAudience = builder.Configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("JWT audience is not configured.");

        // Overriding the PLACEHOLDER secret key with the real one from the ENVIRONMENT VARIABLE.

        string jwtSecret;
        
        if(builder.Environment.IsEnvironment(TestEnvironment))
        {
            jwtSecret = builder.Configuration["Jwt:SecretKey"] = "this-is-a-test-secret-key-with-at-least-32-chars";
        }
        else
        {
            jwtSecret = builder.Configuration["Jwt:SecretKey"] = LoadJwtSecret();
        }
        
        
        /*var jwtSecretKey = builder.Configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("JWT secret key is not configured.");*/

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });
        
    #endregion
        
        builder.Services.AddScoped<IGenreService, GenreService>();
        builder.Services.AddScoped<IDeveloperService, DeveloperService>();
        builder.Services.AddScoped<IPublisherService, PublisherService>();
        builder.Services.AddScoped<IGameService, GameService>();
        builder.Services.AddScoped<IAuthService, AuthService>();

        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        // builder.Services.AddOpenApi();
        
        builder.Services.AddEndpointsApiExplorer();
        
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Vapor API",
                Version = "v1",
                Description = "A Minimal API for the Vapor game catalog."
            });

            options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Description = "Paste only the JWT token."
            });
            
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("bearer", document)] = []
            });
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            // app.MapOpenApi();
            
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Vapor API v1");
                options.RoutePrefix = "swagger";
            });
        }
        
        app.UseMiddleware<GlobalExceptionMiddleware>();

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();
        
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<VaporDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            
            dbContext.SeedAsync().Wait();
            SeedData.SeedAuthAsync(userManager, roleManager).Wait();
        }

        // TODO: Add endpoints mapping here
        app.MapGenreEndpoints()
        .MapDeveloperEndpoints()
        .MapPublisherEndpoints()
        .MapGameEndpoints()
        .MapAuthEndpoints();
        
        app.Run();
    }
    
    private static string LoadConnectionString()
    {
        const string envUserName = "DB_USERNAME";
        const string envPassword = "DB_PASSWORD";
        const string path = "EnvironmentVariables.env";
        Env.Load(path);
        
        var userName = Env.GetString(envUserName);
        var password = Env.GetString(envPassword);
        
        if(userName == null || password == null)
        {
            // Ensure that the environment variables are set to the variables used for the connection string
            Env.TraversePath().Load(path);
            userName = Env.GetString(envUserName);
            password = Env.GetString(envPassword);
        }
        
        // If you use a different port for the PostGreSQL docker container, change the port number here.
        return $"Host=localhost;Port=5432;Database=vapor_db;Username={userName};Password={password};";
    }
    
    private static string LoadJwtSecret()
    {
        // The minimum length for a 256-bit key is 32 characters, but at least 45 is recommended.
        // Use this website to generate a JWT secret key: https://randomkeygen.com/jwt-secret
        // Set algorithm to Hs256 and format to Base64. The generated keys should be 45 characters long.
        const int minLength = 32;
        const string envSecretKey = "JWT_SECRET_KEY";
        const string path = "EnvironmentVariables.env";
        Env.Load(path);

        var jwtSecret = Env.GetString(envSecretKey);
        
        if(jwtSecret == null)
        {
            Env.TraversePath().Load(path);
            jwtSecret = Env.GetString(envSecretKey);
        }

        if(jwtSecret == null || jwtSecret.Length < minLength)
        {
            throw new InvalidOperationException("JWT secret key is not configured or is too short.");
        }
        
        return jwtSecret;
    }
}