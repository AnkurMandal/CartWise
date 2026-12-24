using CartWise.Api.Dtos;

namespace CartWise.Api.Services;

public interface IShoppingListService
{
    Task<ShoppingListDto> GetAsync(int userId, string pincode);
    Task AddAsync(int userId, AddToListRequest request);
    Task SetQuantityAsync(int userId, int itemId, int quantity);
    Task RemoveAsync(int userId, int itemId);
}
