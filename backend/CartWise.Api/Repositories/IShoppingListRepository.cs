using CartWise.Api.Entities;

namespace CartWise.Api.Repositories;

public interface IShoppingListRepository
{
    /// <summary>Returns the user's whole list, including the item details.</summary>
    Task<List<ShoppingListItem>> GetForUserAsync(int userId);

    Task<ShoppingListItem?> GetLineAsync(int userId, int itemId);
    Task<int> CountAsync(int userId);
    void Add(ShoppingListItem line);
    void Remove(ShoppingListItem line);
    Task SaveChangesAsync();
}
