using CartWise.Api.Entities;

namespace CartWise.Api.Repositories;

public interface IAlertRepository
{
    /// <summary>All active alerts of all users. Used by the background job.</summary>
    Task<List<PriceAlert>> GetActiveAsync();

    Task<List<PriceAlert>> GetActiveForUserAsync(int userId);
    Task<PriceAlert?> GetActiveAsync(int userId, int itemId, string pincode);
    Task<PriceAlert?> GetByIdAsync(int id);
    void Add(PriceAlert alert);
    void Remove(PriceAlert alert);
    Task SaveChangesAsync();
}
