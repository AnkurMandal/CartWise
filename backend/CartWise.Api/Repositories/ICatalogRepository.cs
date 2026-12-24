using CartWise.Api.Entities;

namespace CartWise.Api.Repositories;

/// <summary>Reads the small lookup tables: stores and categories.</summary>
public interface ICatalogRepository
{
    Task<List<Store>> GetStoresAsync();
    Task<List<Category>> GetCategoriesAsync();
    Task<bool> StoreExistsAsync(int id);
    Task<bool> CategoryExistsAsync(int id);
}
