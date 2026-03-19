using Microsoft.EntityFrameworkCore;
using VaporApi.Common.Exceptions;
using VaporApi.Data;
using VaporApi.Data.Entities;
using VaporApi.DTOs;
using VaporApi.Services.Interfaces;

namespace VaporApi.Services.Implementations;

public class PublisherService : IPublisherService
{
    private readonly VaporDbContext _dbContext;
    
    public PublisherService(VaporDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    #region CrudMethods
    
    public async Task<List<PublisherResponse>> GetAllAsync()
    {
        var publishers = await _dbContext.Publishers
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(MapPublisherToResponse())
            .ToListAsync();
        
        return publishers.Count == 0 ? throw new NotFoundException("No publishers found") : publishers;
    }

    public async Task<PublisherResponse> GetByIdAsync(int id)
    {
        var publisher = await _dbContext.Publishers
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(MapPublisherToResponse())
            .FirstOrDefaultAsync();
        
        return publisher ?? throw new NotFoundException($"Publisher with id '{id}' not found");
    }

    public async Task<PublisherResponse> CreateAsync(CreatePublisherRequest publisher)
    {
        ValidateRequest(publisher.Name, publisher.Country);
        
        var (normalizedPublisher, normalizedNameToLower) = NormalizeData(publisher);
        
        if (await _dbContext.Publishers.AnyAsync(p => p.NameLowerCase.Trim() == normalizedNameToLower))
            ThrowIfPublisherExists(normalizedPublisher.Name);
        
        var newPublisher = new Publisher(normalizedPublisher.Name, normalizedPublisher.Country);
        
        _dbContext.Publishers.Add(newPublisher);
        await _dbContext.SaveChangesAsync();
        
        return MapPublisherToResponse(newPublisher);
    }

    public async Task<PublisherResponse> UpdateAsync(int id, UpdatePublisherRequest publisher)
    {
        ValidateRequest(publisher.Name, publisher.Country);
        
        var existingPublisher = await _dbContext.Publishers.FirstOrDefaultAsync(p => p.Id == id);
        
        if (existingPublisher == null)
            throw new NotFoundException($"Publisher with id '{id}' not found");
        
        var (normalizedPublisher, normalizedNameToLower) = NormalizeData(publisher);
        
        if (await _dbContext.Publishers.AnyAsync(p => p.NameLowerCase.Trim() == normalizedNameToLower && p.Id != id))
            ThrowIfPublisherExists(normalizedPublisher.Name);
        
        existingPublisher.Name = normalizedPublisher.Name;
        existingPublisher.NameLowerCase = normalizedNameToLower;
        existingPublisher.Country = normalizedPublisher.Country;
        
        await _dbContext.SaveChangesAsync();
        
        return MapPublisherToResponse(existingPublisher);
    }

    public async Task DeleteAsync(int id)
    {
        var publisher = await _dbContext.Publishers.FindAsync(id);
        
        if (publisher == null)
            throw new NotFoundException($"Publisher with id '{id}' not found");
        
        var publisherGames = await _dbContext.Games.AsNoTracking().AnyAsync(g => g.PublisherId == id);
        
        if (publisherGames)
            throw new ConflictException($"Publisher '{publisher.Name}' with id '{id}' cannot be deleted as it is referenced by one or more games");
        
        _dbContext.Publishers.Remove(publisher);
        await _dbContext.SaveChangesAsync();
    }
    
    #endregion
    
    #region Helpers

    private static System.Linq.Expressions.Expression<Func<Publisher, PublisherResponse>> MapPublisherToResponse()
    {
        return publisher => new PublisherResponse(
            publisher.Id, 
            publisher.Name, 
            publisher.Country,
            publisher.Games.Count());
    }
    
    private static PublisherResponse MapPublisherToResponse(Publisher publisher)
    {
        return new PublisherResponse(
            publisher.Id, 
            publisher.Name, 
            publisher.Country,
            publisher.Games.Count);
    }

    private static (T, string) NormalizeData<T>(T data)
    {
        if (data is CreatePublisherRequest createPublisher)
        {
            var normalizedName = createPublisher.Name.Trim();
            var normalizedCountry = createPublisher.Country.Trim();
            var normalizedRequest = new CreatePublisherRequest(normalizedName, normalizedCountry);
            
            return ((T)(object)normalizedRequest, normalizedName.ToLowerInvariant());
        }
        
        if (data is UpdatePublisherRequest updatePublisher)
        {
            var normalizedName = updatePublisher.Name.Trim();
            var normalizedCountry = updatePublisher.Country.Trim();
            var normalizedRequest = new UpdatePublisherRequest(normalizedName, normalizedCountry);
            
            return ((T)(object)normalizedRequest, normalizedName.ToLowerInvariant());
        }
        
        throw new ArgumentException($"Unsupported request type: {typeof(T).Name}", nameof(data));
    }

    private static void ValidateRequest(string name, string country)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(country))
            throw new BadRequestException("Name and/or country cannot be empty");
    }
    
    private static void ThrowIfPublisherExists(string name) =>
        throw new ConflictException($"Publisher with name '{name}' already exists");
    
    #endregion
}