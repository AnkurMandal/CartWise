using CartWise.Api.Entities;

namespace CartWise.Api.Repositories;

public interface IPriceHistoryRepository
{
    Task<List<PriceHistory>> GetForItemAsync(int itemId, string pincode, DateOnly from);
    Task<List<PriceHistory>> GetForDateAsync(DateOnly date);
    void Add(PriceHistory history);
    Task SaveChangesAsync();
}
