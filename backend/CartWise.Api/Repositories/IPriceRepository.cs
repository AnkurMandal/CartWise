using CartWise.Api.Entities;

namespace CartWise.Api.Repositories;

public interface IPriceRepository
{
    Task<List<Price>> GetForItemsAsync(IReadOnlyCollection<int> itemIds, string pincode);
    Task<Price?> GetAsync(int itemId, int storeId, string pincode);
    void Add(Price price);
    Task SaveChangesAsync();
}
