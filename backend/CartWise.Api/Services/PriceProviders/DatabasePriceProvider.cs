using CartWise.Api.Repositories;

namespace CartWise.Api.Services.PriceProviders;

/// <summary>Reads prices from the Prices table (seed data and admin updates).</summary>
public class DatabasePriceProvider(IPriceRepository prices) : IPriceProvider
{
    public async Task<List<StorePrice>> GetPricesAsync(IReadOnlyCollection<int> itemIds, string pincode)
    {
        var rows = await prices.GetForItemsAsync(itemIds, pincode);
        return rows.Select(p => new StorePrice(p.ItemId, p.StoreId, p.Amount, p.UpdatedAt)).ToList();
    }
}
