using CartWise.Api.Data;
using CartWise.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Repositories;

public class ShoppingListRepository(AppDbContext db) : IShoppingListRepository
{
    public Task<List<ShoppingListItem>> GetForUserAsync(int userId) =>
        db.ShoppingListItems
            .AsNoTracking()
            .Include(l => l.Item)
            .Where(l => l.UserId == userId)
            .OrderBy(l => l.Id) // in the order they were added
            .ToListAsync();

    public Task<ShoppingListItem?> GetLineAsync(int userId, int itemId) =>
        db.ShoppingListItems.FirstOrDefaultAsync(l => l.UserId == userId && l.ItemId == itemId);

    public Task<int> CountAsync(int userId) => db.ShoppingListItems.CountAsync(l => l.UserId == userId);

    public void Add(ShoppingListItem line) => db.ShoppingListItems.Add(line);

    public void Remove(ShoppingListItem line) => db.ShoppingListItems.Remove(line);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
