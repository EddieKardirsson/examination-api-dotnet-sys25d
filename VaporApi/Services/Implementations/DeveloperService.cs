using Microsoft.EntityFrameworkCore;
using VaporApi.Common.Exceptions;
using VaporApi.Data;
using VaporApi.Data.Entities;
using VaporApi.DTOs;
using VaporApi.Services.Interfaces;

namespace VaporApi.Services.Implementations;

public class DeveloperService : IDeveloperService
{
    private readonly VaporDbContext _dbContext;
    
    public DeveloperService(VaporDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    #region CrudMethods
    
    public async Task<List<DeveloperResponse>> GetAllAsync()
    {
        var developers = await _dbContext.Developers
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(MapDeveloperToResponse())
            .ToListAsync();
        
        return developers.Count == 0 ? throw new NotFoundException("No developers found") : developers;
    }

    public async Task<DeveloperResponse> GetByIdAsync(int id)
    {
        var developer = await _dbContext.Developers
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(MapDeveloperToResponse())
            .FirstOrDefaultAsync();
        
        return developer ?? throw new NotFoundException($"Developer with id '{id}' not found");
    }

    public async Task<DeveloperResponse> CreateAsync(CreateDeveloperRequest developer)
    {
        ValidateRequest(developer.Name, developer.Country);
        
        var (normalizedDeveloper, normalizedNameToLower) = NormalizeData(developer);
        
        if (await _dbContext.Developers.AnyAsync(d => d.NameLowerCase.Trim() == normalizedNameToLower))
            ThrowIfDeveloperExists(normalizedDeveloper.Name);
        
        var newDeveloper = new Developer(normalizedDeveloper.Name, normalizedDeveloper.Country);
        
        _dbContext.Developers.Add(newDeveloper);
        await _dbContext.SaveChangesAsync();
        
        return MapDeveloperToResponse(newDeveloper);
    }

    public async Task<DeveloperResponse> UpdateAsync(int id, UpdateDeveloperRequest developer)
    {
        ValidateRequest(developer.Name, developer.Country);
        
        var existingDeveloper = await _dbContext.Developers.FirstOrDefaultAsync(d => d.Id == id);
        
        if (existingDeveloper == null)
            throw new NotFoundException($"Developer with id '{id}' not found");
        
        var (normalizedDeveloper, normalizedNameToLower) = NormalizeData(developer);
        
        if (await _dbContext.Developers.AnyAsync(d => d.NameLowerCase.Trim() == normalizedNameToLower && d.Id != id))
            ThrowIfDeveloperExists(normalizedDeveloper.Name);
        
        existingDeveloper.Name = normalizedDeveloper.Name;
        existingDeveloper.NameLowerCase = normalizedNameToLower;
        existingDeveloper.Country = normalizedDeveloper.Country;
        
        await _dbContext.SaveChangesAsync();
        
        return MapDeveloperToResponse(existingDeveloper);
    }

    public async Task DeleteAsync(int id)
    {
        var developer = await _dbContext.Developers.FindAsync(id);
        
        if (developer == null)
            throw new NotFoundException($"Developer with id '{id}' not found");
        
        var developerGames = await _dbContext.Games.AsNoTracking().AnyAsync(g => g.DeveloperId == id);
        
        if (developerGames)
            throw new ConflictException($"Developer '{developer.Name}' with id '{id}' cannot be deleted as it is referenced by one or more games");
        
        _dbContext.Developers.Remove(developer);
        await _dbContext.SaveChangesAsync();
    }
    
    #endregion
    
    #region Helpers
    
    private static System.Linq.Expressions.Expression<Func<Developer, DeveloperResponse>> MapDeveloperToResponse()
    {
        return developer => new DeveloperResponse(
            developer.Id, 
            developer.Name, 
            developer.Country,
            developer.Games.Count()); 
    }
    
    private static DeveloperResponse MapDeveloperToResponse(Developer developer)
    {
        return new DeveloperResponse(
            developer.Id, 
            developer.Name, 
            developer.Country,
            developer.Games.Count);
    }
    
    private static (T, string) NormalizeData<T>(T data)
    {
        if (data is CreateDeveloperRequest createDeveloper)
        {
            var normalizedName = createDeveloper.Name.Trim();
            var normalizedCountry = createDeveloper.Country.Trim();
            var normalizedRequest = new CreateDeveloperRequest(normalizedName, normalizedCountry);
            
            return ((T)(object)normalizedRequest, normalizedName.ToLowerInvariant());
        }

        if (data is UpdateDeveloperRequest updateDeveloper)
        {
            var normalizedName = updateDeveloper.Name.Trim();
            var normalizedCountry = updateDeveloper.Country.Trim();
            var normalizedRequest = new UpdateDeveloperRequest(normalizedName, normalizedCountry);
            
            return ((T)(object)normalizedRequest, normalizedName.ToLowerInvariant());
        }
        
        throw new ArgumentException($"Unsupported request type: {typeof(T).Name}", nameof(data));
    }
    
    private static void ValidateRequest(string name, string country)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(country))
            throw new BadRequestException("Name and/or country cannot be empty");
    }
    
    private static void ThrowIfDeveloperExists(string name) =>
        throw new ConflictException($"Developer with name '{name}' already exists");
    
    #endregion
}