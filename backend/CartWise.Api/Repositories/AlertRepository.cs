using CartWise.Api.Data;
using CartWise.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Repositories;

public class AlertRepository(AppDbContext db) : IAlertRepository
{
    public Task<List<PriceAlert>> GetActiveAsync() =>
        db.PriceAlerts.Include(a => a.Item).Where(a => a.IsActive).ToListAsync();

    public Task<List<PriceAlert>> GetActiveForUserAsync(int userId) =>
        db.PriceAlerts
            .AsNoTracking()
            .Include(a => a.Item)
            .Where(a => a.UserId == userId && a.IsActive)
            .OrderBy(a => a.Item.Name)
            .ToListAsync();

    public Task<PriceAlert?> GetActiveAsync(int userId, int itemId, string pincode) =>
        db.PriceAlerts.FirstOrDefaultAsync(a =>
            a.UserId == userId && a.ItemId == itemId && a.Pincode == pincode && a.IsActive);

    public Task<PriceAlert?> GetByIdAsync(int id) => db.PriceAlerts.FirstOrDefaultAsync(a => a.Id == id);

    public void Add(PriceAlert alert) => db.PriceAlerts.Add(alert);

    public void Remove(PriceAlert alert) => db.PriceAlerts.Remove(alert);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
