using CartWise.Api.Dtos;
using CartWise.Api.Entities;
using CartWise.Api.Exceptions;
using CartWise.Api.Repositories;
using CartWise.Api.Services.PriceProviders;

namespace CartWise.Api.Services;

public class PriceService(
    IItemRepository items,
    ICatalogRepository catalog,
    IPriceRepository prices,
    IPriceHistoryRepository history,
    IPriceProvider priceProvider) : IPriceService
{
    public async Task<PagedResult<ItemComparisonDto>> CompareAsync(CompareQuery query)
    {
        var (found, totalCount) = await items.SearchAsync(
            query.Search, query.CategoryId, query.Page, query.PageSize);

        var rows = await BuildRowsAsync(found, query.Pincode);
        return new PagedResult<ItemComparisonDto>(rows, query.Page, query.PageSize, totalCount);
    }

    public async Task<ItemComparisonDto> CompareItemAsync(int itemId, string pincode)
    {
        var item = await items.GetByIdAsync(itemId)
            ?? throw new NotFoundException($"Item {itemId} was not found.");

        var rows = await BuildRowsAsync([item], pincode);
        return rows[0];
    }

    /// <summary>Daily prices for the last few days, one series per store that sells the item.</summary>
    public async Task<List<StoreHistoryDto>> GetHistoryAsync(int itemId, string pincode, int days)
    {
        if (!await items.ExistsAsync(itemId))
            throw new NotFoundException($"Item {itemId} was not found.");

        var from = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1 - days); // today counts as one day
        var pointsByStore = (await history.GetForItemAsync(itemId, pincode, from)).ToLookup(h => h.StoreId);

        return (await catalog.GetStoresAsync())
            .Where(store => pointsByStore.Contains(store.Id))
            .Select(store => new StoreHistoryDto(
                store.Id, store.Name,
                pointsByStore[store.Id].Select(h => new PricePointDto(h.Date, h.Amount)).ToList()))
            .ToList();
    }

    /// <summary>Updates the price if it exists, otherwise adds it.</summary>
    public async Task SetPriceAsync(SetPriceRequest request)
    {
        if (!await items.ExistsAsync(request.ItemId))
            throw new NotFoundException($"Item {request.ItemId} was not found.");

        if (!await catalog.StoreExistsAsync(request.StoreId))
            throw new NotFoundException($"Store {request.StoreId} was not found.");

        var price = await prices.GetAsync(request.ItemId, request.StoreId, request.Pincode);
        if (price is null)
        {
            price = new Price { ItemId = request.ItemId, StoreId = request.StoreId, Pincode = request.Pincode };
            prices.Add(price);
        }

        price.Amount = request.Amount;
        price.UpdatedAt = DateTime.UtcNow;
        await prices.SaveChangesAsync();
    }

    private async Task<List<ItemComparisonDto>> BuildRowsAsync(List<Item> found, string pincode)
    {
        var stores = await catalog.GetStoresAsync();

        // Fetch prices for the whole page in one call, not one call per item (the "N+1" problem).
        var itemIds = found.Select(i => i.Id).ToList();
        var pricesByItem = (await priceProvider.GetPricesAsync(itemIds, pincode)).ToLookup(p => p.ItemId);

        return found.Select(item => BuildRow(item, stores, pricesByItem[item.Id].ToList())).ToList();
    }

    private static ItemComparisonDto BuildRow(Item item, List<Store> stores, List<StorePrice> itemPrices)
    {
        decimal? lowest = itemPrices.Count > 0 ? itemPrices.Min(p => p.Amount) : null;

        // Every store gets a cell, even without a price, so all rows have the same columns.
        var cells = stores.Select(store =>
        {
            var price = itemPrices.FirstOrDefault(p => p.StoreId == store.Id);
            var isCheapest = price is not null && price.Amount == lowest; // more than one store can tie
            return new StorePriceDto(store.Id, store.Name, price?.Amount, isCheapest, price?.UpdatedAt);
        }).ToList();

        return new ItemComparisonDto(item.Id, item.Name, item.Unit, item.CategoryId, item.Category.Name, lowest, cells);
    }
}
