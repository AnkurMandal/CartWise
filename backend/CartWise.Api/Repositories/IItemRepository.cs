using CartWise.Api.Entities;

namespace CartWise.Api.Repositories;

public interface IItemRepository
{
    /// <summary>Returns one page of matching items and the total number of matches.</summary>
    Task<(List<Item> Items, int TotalCount)> SearchAsync(string? search, int? categoryId, int page, int pageSize);

    Task<Item?> GetByIdAsync(int id);
    Task<List<int>> GetAllIdsAsync();
    Task<bool> ExistsAsync(int id);

    /// <summary>Checks if another item already uses this name and unit.</summary>
    Task<bool> IsDuplicateAsync(string name, string unit, int? ignoreId = null);

    void Add(Item item);
    Task SaveChangesAsync();
}
