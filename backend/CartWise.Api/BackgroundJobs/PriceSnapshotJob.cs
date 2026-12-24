using CartWise.Api.Entities;
using CartWise.Api.Repositories;
using CartWise.Api.Services.PriceProviders;

namespace CartWise.Api.BackgroundJobs;

/// <summary>
/// Saves today's prices in the history table. It can run many times a day:
/// the first run adds today's rows, and later runs only update prices that changed.
/// </summary>
public class PriceSnapshotJob(
    IPriceProvider priceProvider,
    IPriceRepository prices,
    IItemRepository items,
    IPriceHistoryRepository history)
{
    public async Task RunAsync(DateOnly today)
    {
        var itemIds = await items.GetAllIdsAsync();
        var saved = (await history.GetForDateAsync(today)).ToDictionary(h => (h.ItemId, h.StoreId, h.Pincode));

        foreach (var pincode in await prices.GetPincodesAsync())
        {
            foreach (var price in await priceProvider.GetPricesAsync(itemIds, pincode))
            {
                if (saved.TryGetValue((price.ItemId, price.StoreId, pincode), out var row))
                {
                    row.Amount = price.Amount;
                    continue;
                }

                history.Add(new PriceHistory
                {
                    ItemId = price.ItemId,
                    StoreId = price.StoreId,
                    Pincode = pincode,
                    Amount = price.Amount,
                    Date = today
                });
            }
        }

        await history.SaveChangesAsync();
    }
}
