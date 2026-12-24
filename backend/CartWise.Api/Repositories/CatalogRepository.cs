using CartWise.Api.Data;
using CartWise.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Repositories;

public class CatalogRepository(AppDbContext db) : ICatalogRepository
{
    public Task<List<Store>> GetStoresAsync() =>
        db.Stores.AsNoTracking().OrderBy(s => s.Id).ToListAsync();

    public Task<List<Category>> GetCategoriesAsync() =>
        db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

    public Task<bool> StoreExistsAsync(int id) => db.Stores.AnyAsync(s => s.Id == id);

    public Task<bool> CategoryExistsAsync(int id) => db.Categories.AnyAsync(c => c.Id == id);
}
