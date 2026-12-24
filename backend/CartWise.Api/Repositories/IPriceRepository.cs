using CartWise.Api.Entities;

namespace CartWise.Api.Repositories;

public interface IPriceRepository
{
    Task<List<Price>> GetForItemsAsync(IReadOnlyCollection<int> itemIds, string pincode);
    Task<Price?> GetAsync(int itemId, int storeId, string pincode);
    /// <summary>All pincodes that have prices.</summary>
    Task<List<string>> GetPincodesAsync();

    void Add(Price price);
    Task SaveChangesAsync();
}
