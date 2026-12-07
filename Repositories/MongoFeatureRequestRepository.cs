using FeatureRequestForum.Models;
using MongoDB.Driver;

namespace FeatureRequestForum.Repositories;

public class MongoFeatureRequestRepository : IFeatureRequestRepository
{
    private readonly IMongoCollection<FeatureRequest> _featureRequests;

    public MongoFeatureRequestRepository(IMongoDatabase database)
    {
        _featureRequests = database.GetCollection<FeatureRequest>("FeatureRequests");
    }

    public async Task<List<FeatureRequest>> GetAllAsync()
    {
        return await _featureRequests
        //No show merged requests in the list
            .Find(fr => fr.MergedIntoId == null)
            .SortByDescending(fr => fr.VoteCount)
            .ThenByDescending(fr => fr.CreatedAt)
            .ToListAsync();
    }

    public async Task<FeatureRequest?> GetByIdAsync(Guid id)
    {
        return await _featureRequests.Find(fr => fr.Id == id).FirstOrDefaultAsync();
    }

    public async Task CreateAsync(FeatureRequest featureRequest)
    {
        await _featureRequests.InsertOneAsync(featureRequest);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _featureRequests.DeleteOneAsync(fr => fr.Id == id);
    }
}