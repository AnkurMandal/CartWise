using CartWise.Api.Data;
using CartWise.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Repositories;

public class PriceRepository(AppDbContext db) : IPriceRepository
{
    public Task<List<Price>> GetForItemsAsync(IReadOnlyCollection<int> itemIds, string pincode) =>
        db.Prices
            .AsNoTracking()
            .Where(p => itemIds.Contains(p.ItemId) && p.Pincode == pincode)
            .ToListAsync();

    public Task<Price?> GetAsync(int itemId, int storeId, string pincode) =>
        db.Prices.FirstOrDefaultAsync(p => p.ItemId == itemId && p.StoreId == storeId && p.Pincode == pincode);

    public Task<List<string>> GetPincodesAsync() => db.Prices.Select(p => p.Pincode).Distinct().ToListAsync();

    public void Add(Price price) => db.Prices.Add(price);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
