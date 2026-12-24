using CartWise.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Data;

/// <summary>Fills an empty database with sample stores, items, prices and 30 days of price history.</summary>
public static class DbSeeder
{
    private const string BengaluruPincode = "560001";
    private const string DelhiPincode = "110001";
    private const int HistoryDays = 30;

    public static async Task SeedAsync(AppDbContext db)
    {
        // Safe to call on every startup: it does nothing once data exists.
        if (await db.Stores.AnyAsync())
            return;

        // A fixed seed gives the same "random" prices on every machine.
        var random = new Random(42);

        var stores = SeedCatalog.CreateStores();
        db.Stores.AddRange(stores);

        var categories = SeedCatalog.Items
            .Select(i => i.Category)
            .Distinct()
            .ToDictionary(name => name, name => new Category { Name = name });

        foreach (var seed in SeedCatalog.Items)
        {
            var item = new Item { Name = seed.Name, Unit = seed.Unit, Category = categories[seed.Category] };
            db.Items.Add(item);

            // Same order as SeedCatalog.CreateStores().
            decimal?[] amounts = [seed.Blinkit, seed.Zepto, seed.Instamart, seed.BigBasket];

            for (var i = 0; i < stores.Count; i++)
            {
                if (amounts[i] is not { } amount)
                    continue; // this store does not sell the item

                AddPriceWithHistory(db, random, item, stores[i], BengaluruPincode, amount);

                // Delhi prices are up to 6% lower or higher, to show location-based pricing.
                AddPriceWithHistory(db, random, item, stores[i], DelhiPincode, Vary(random, amount, 0.06));
            }
        }

        // One SaveChanges call = one transaction, so we never end up with half the seed data.
        await db.SaveChangesAsync();
    }

    private static void AddPriceWithHistory(
        AppDbContext db, Random random, Item item, Store store, string pincode, decimal currentAmount)
    {
        db.Prices.Add(new Price
        {
            Item = item,
            Store = store,
            Pincode = pincode,
            Amount = currentAmount,
            UpdatedAt = DateTime.UtcNow
        });

        // Walk backwards from today. The price stays flat and changes on about 1 day in 6.
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var amount = currentAmount;

        for (var daysAgo = 0; daysAgo < HistoryDays; daysAgo++)
        {
            if (daysAgo > 0 && random.Next(6) == 0)
                amount = Vary(random, currentAmount, 0.10);

            db.PriceHistories.Add(new PriceHistory
            {
                Item = item,
                Store = store,
                Pincode = pincode,
                Amount = amount,
                Date = today.AddDays(-daysAgo)
            });
        }
    }

    /// <summary>Moves an amount up or down by at most <paramref name="maxChange"/> (0.10 = 10%), in whole rupees.</summary>
    private static decimal Vary(Random random, decimal amount, double maxChange)
    {
        var factor = 1 + (random.NextDouble() * 2 - 1) * maxChange;
        return Math.Round(amount * (decimal)factor);
    }
}
