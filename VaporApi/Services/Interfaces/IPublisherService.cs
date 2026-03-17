using VaporApi.DTOs;

namespace VaporApi.Services.Interfaces;

public interface IPublisherService
{
    Task<List<PublisherResponse>> GetAllAsync();
    Task<PublisherResponse> GetByIdAsync(int id);
    Task<PublisherResponse> CreateAsync(CreatePublisherRequest publisher);
    Task<PublisherResponse> UpdateAsync(int id, UpdatePublisherRequest publisher);
    Task DeleteAsync(int id);
}