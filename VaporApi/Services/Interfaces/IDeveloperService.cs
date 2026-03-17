using VaporApi.DTOs;

namespace VaporApi.Services.Interfaces;

public interface IDeveloperService
{
    Task<List<DeveloperResponse>> GetAllAsync();
    Task<DeveloperResponse> GetByIdAsync(int id);
    Task<DeveloperResponse> CreateAsync(CreateDeveloperRequest developer);
    Task<DeveloperResponse> UpdateAsync(int id, UpdateDeveloperRequest developer);
    Task DeleteAsync(int id);
}