using CartWise.Api.Data;
using CartWise.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Repositories;

public class ItemRepository(AppDbContext db) : IItemRepository
{
    public async Task<(List<Item> Items, int TotalCount)> SearchAsync(
        string? search, int? categoryId, int page, int pageSize)
    {
        // Nothing runs in SQL until CountAsync / ToListAsync, so filters can be added step by step.
        var query = db.Items.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(i => i.Name.Contains(term));
        }

        if (categoryId is not null)
            query = query.Where(i => i.CategoryId == categoryId);

        var totalCount = await query.CountAsync();

        var items = await query
            .Include(i => i.Category)
            .OrderBy(i => i.Name)
            .ThenBy(i => i.Id) // some items share a name, so this keeps the page order stable
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public Task<Item?> GetByIdAsync(int id) =>
        db.Items.Include(i => i.Category).FirstOrDefaultAsync(i => i.Id == id);

    public Task<List<int>> GetAllIdsAsync() => db.Items.Select(i => i.Id).ToListAsync();

    public Task<bool> ExistsAsync(int id) => db.Items.AnyAsync(i => i.Id == id);

    public Task<bool> IsDuplicateAsync(string name, string unit, int? ignoreId = null) =>
        db.Items.AnyAsync(i => i.Name == name && i.Unit == unit && i.Id != ignoreId);

    public void Add(Item item) => db.Items.Add(item);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
