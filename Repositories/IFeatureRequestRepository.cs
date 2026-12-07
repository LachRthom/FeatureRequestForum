using FeatureRequestForum.Models;

namespace FeatureRequestForum.Repositories;

public interface IFeatureRequestRepository
{
    Task<List<FeatureRequest>> GetAllAsync();
    Task<FeatureRequest?> GetByIdAsync(Guid id);
    Task CreateAsync(FeatureRequest featureRequest);
    Task DeleteAsync(Guid id);
} 