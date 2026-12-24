using CartWise.Api.Data;
using CartWise.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Repositories;

public class PriceHistoryRepository(AppDbContext db) : IPriceHistoryRepository
{
    public Task<List<PriceHistory>> GetForItemAsync(int itemId, string pincode, DateOnly from) =>
        db.PriceHistories
            .AsNoTracking()
            .Where(h => h.ItemId == itemId && h.Pincode == pincode && h.Date >= from)
            .OrderBy(h => h.Date)
            .ToListAsync();

    public Task<List<PriceHistory>> GetForDateAsync(DateOnly date) =>
        db.PriceHistories.Where(h => h.Date == date).ToListAsync();

    public void Add(PriceHistory history) => db.PriceHistories.Add(history);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
