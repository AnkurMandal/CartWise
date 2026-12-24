using CartWise.Api.Dtos;
using CartWise.Api.Entities;
using CartWise.Api.Exceptions;
using CartWise.Api.Repositories;
using CartWise.Api.Services.PriceProviders;

namespace CartWise.Api.Services;

public class ShoppingListService(
    IShoppingListRepository shoppingList,
    IItemRepository items,
    ICatalogRepository catalog,
    IPriceProvider priceProvider) : IShoppingListService
{
    private const int MaxItems = 50;
    private const int MaxQuantity = 99;

    /// <summary>Loads the list, the stores and the prices, then lets CartOptimizer do the calculations.</summary>
    public async Task<ShoppingListDto> GetAsync(int userId, string pincode)
    {
        var lines = (await shoppingList.GetForUserAsync(userId))
            .Select(l => new CartLine(l.ItemId, l.Item.Name, l.Item.Unit, l.Quantity))
            .ToList();

        var stores = await catalog.GetStoresAsync();
        var prices = await priceProvider.GetPricesAsync(lines.Select(l => l.ItemId).ToList(), pincode);

        return CartOptimizer.Compare(lines, stores, prices);
    }

    /// <summary>Adds the item. If it is already on the list, increases the quantity instead.</summary>
    public async Task AddAsync(int userId, AddToListRequest request)
    {
        if (!await items.ExistsAsync(request.ItemId))
            throw new NotFoundException($"Item {request.ItemId} was not found.");

        var line = await shoppingList.GetLineAsync(userId, request.ItemId);
        if (line is null)
        {
            if (await shoppingList.CountAsync(userId) >= MaxItems)
                throw new BadRequestException($"A shopping list can have at most {MaxItems} different items.");

            line = new ShoppingListItem { UserId = userId, ItemId = request.ItemId };
            shoppingList.Add(line);
        }

        if (line.Quantity + request.Quantity > MaxQuantity)
            throw new BadRequestException($"You can add at most {MaxQuantity} of one item.");

        line.Quantity += request.Quantity;
        await shoppingList.SaveChangesAsync();
    }

    public async Task SetQuantityAsync(int userId, int itemId, int quantity)
    {
        var line = await FindLineAsync(userId, itemId);
        line.Quantity = quantity;
        await shoppingList.SaveChangesAsync();
    }

    public async Task RemoveAsync(int userId, int itemId)
    {
        shoppingList.Remove(await FindLineAsync(userId, itemId));
        await shoppingList.SaveChangesAsync();
    }

    private async Task<ShoppingListItem> FindLineAsync(int userId, int itemId) =>
        await shoppingList.GetLineAsync(userId, itemId)
        ?? throw new NotFoundException($"Item {itemId} is not on your shopping list.");
}
