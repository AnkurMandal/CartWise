using System.Collections.Immutable;
using CartWise.Api.Dtos;
using CartWise.Api.Entities;
using CartWise.Api.Services.PriceProviders;

namespace CartWise.Api.Services;

/// <summary>One item the user wants to buy.</summary>
public record CartLine(int ItemId, string Name, string Unit, int Quantity);

/// <summary>
/// Finds the cheapest way to buy a shopping list. It only does calculations: no database and no HTTP,
/// so it is easy to unit test.
/// </summary>
public static class CartOptimizer
{
    public static ShoppingListDto Compare(
        IReadOnlyList<CartLine> lines, IReadOnlyList<Store> stores, IReadOnlyList<StorePrice> prices)
    {
        var priceTable = prices.ToDictionary(p => (p.StoreId, p.ItemId), p => p.Amount);

        var items = lines.Select(line => FindCheapestStores(line, stores, priceTable)).ToList();

        // An item that no store sells cannot be bought anywhere, so leave it out of the totals.
        var buyable = lines.Where(line => stores.Any(s => priceTable.ContainsKey((s.Id, line.ItemId)))).ToList();

        var options = stores
            .Select(store => BuildOrder(store, buyable, priceTable))
            .Where(order => order.Lines.Count > 0)
            .OrderBy(order => order.MissingItems.Count)
            .ThenBy(order => order.Total)
            .ToList();

        var bestSingle = options.FirstOrDefault(order => order.MissingItems.Count == 0);
        var bestSplit = FindBestSplit(buyable, stores, priceTable, bestSingle?.Total);

        return new ShoppingListDto(items, options, bestSingle, bestSplit);
    }

    /// <summary>(a) The cheapest store for one item. More than one store can tie.</summary>
    private static ShoppingListItemDto FindCheapestStores(
        CartLine line, IReadOnlyList<Store> stores, Dictionary<(int, int), decimal> priceTable)
    {
        var sellers = stores.Where(s => priceTable.ContainsKey((s.Id, line.ItemId))).ToList();
        decimal? lowest = sellers.Count > 0 ? sellers.Min(s => priceTable[(s.Id, line.ItemId)]) : null;

        var cheapest = sellers.Where(s => priceTable[(s.Id, line.ItemId)] == lowest).Select(s => s.Name).ToList();
        return new ShoppingListItemDto(line.ItemId, line.Name, line.Unit, line.Quantity, lowest, cheapest);
    }

    /// <summary>(b) The cost of buying these items from one store, including fees.</summary>
    private static StoreOrderDto BuildOrder(
        Store store, IEnumerable<CartLine> lines, Dictionary<(int, int), decimal> priceTable)
    {
        var orderLines = new List<OrderLineDto>();
        var missing = new List<string>();

        foreach (var line in lines)
        {
            if (priceTable.TryGetValue((store.Id, line.ItemId), out var price))
                orderLines.Add(new OrderLineDto(line.ItemId, line.Name, line.Unit, line.Quantity, price * line.Quantity));
            else
                missing.Add(line.Name);
        }

        var subtotal = orderLines.Sum(l => l.Amount);
        var smallCartFee = SmallCartFee(store, subtotal);
        var total = subtotal + store.DeliveryFee + smallCartFee;

        return new StoreOrderDto(
            store.Id, store.Name, orderLines, subtotal, store.DeliveryFee, smallCartFee, total, missing);
    }

    private static decimal SmallCartFee(Store store, decimal subtotal) =>
        subtotal < store.MinimumOrderValue ? store.SmallCartFee : 0;

    /// <summary>(c) Tries every pair of stores. Returns null if no split is cheaper than one store.</summary>
    private static SplitOrderDto? FindBestSplit(
        List<CartLine> lines, IReadOnlyList<Store> stores,
        Dictionary<(int, int), decimal> priceTable, decimal? bestSingleTotal)
    {
        if (lines.Count < 2)
            return null; // nothing to split

        SplitOrderDto? best = null;

        for (var i = 0; i < stores.Count; i++)
        {
            for (var j = i + 1; j < stores.Count; j++)
            {
                var plan = FindCheapestPlan(lines, stores[i], stores[j], priceTable);
                if (plan is null)
                    continue; // some item is not sold in either store

                var first = BuildOrder(stores[i], plan.FirstLines, priceTable);
                var second = BuildOrder(stores[j], plan.SecondLines, priceTable);
                var total = first.Total + second.Total;

                if (total < (best?.Total ?? bestSingleTotal ?? decimal.MaxValue))
                    best = new SplitOrderDto([first, second], total, bestSingleTotal - total);
            }
        }

        return best;
    }

    /// <summary>
    /// Decides which store each item should come from, for one pair of stores.
    ///
    /// Picking the cheaper store for each item is not always best. If a store is just below its minimum
    /// order value, moving one more item there can avoid the small-cart fee.
    ///
    /// Trying every combination would be 2^n plans. Instead we go item by item and, when two plans have the
    /// same subtotals, keep only the cheaper one (dynamic programming). See GetKey for what "same" means.
    /// </summary>
    private static SplitPlan? FindCheapestPlan(
        List<CartLine> lines, Store first, Store second, Dictionary<(int, int), decimal> priceTable)
    {
        var plans = new List<SplitPlan> { new(0, 0, [], []) };

        foreach (var line in lines)
        {
            var next = new Dictionary<(int, int), SplitPlan>();

            foreach (var plan in plans)
            {
                if (priceTable.TryGetValue((first.Id, line.ItemId), out var firstPrice))
                    KeepIfCheaper(plan with
                    {
                        FirstSubtotal = plan.FirstSubtotal + firstPrice * line.Quantity,
                        FirstLines = plan.FirstLines.Add(line)
                    });

                if (priceTable.TryGetValue((second.Id, line.ItemId), out var secondPrice))
                    KeepIfCheaper(plan with
                    {
                        SecondSubtotal = plan.SecondSubtotal + secondPrice * line.Quantity,
                        SecondLines = plan.SecondLines.Add(line)
                    });
            }

            // Paying more for items only makes sense to avoid small-cart fees, so drop plans
            // that already cost more than both fees could give back.
            var cheapest = next.Values.Select(p => p.ItemsTotal).DefaultIfEmpty().Min();
            plans = next.Values
                .Where(p => p.ItemsTotal - cheapest <= first.SmallCartFee + second.SmallCartFee)
                .ToList();

            void KeepIfCheaper(SplitPlan plan)
            {
                var key = GetKey(plan);
                if (!next.TryGetValue(key, out var existing) || plan.ItemsTotal < existing.ItemsTotal)
                    next[key] = plan;
            }
        }

        // Delivery is the same for every plan here, so only the small-cart fees matter.
        return plans.MinBy(p =>
            p.ItemsTotal + SmallCartFee(first, p.FirstSubtotal) + SmallCartFee(second, p.SecondSubtotal));

        // Above the minimum order value the subtotal no longer changes the fee, so it is capped there.
        // Whole rupees are close enough for comparing plans, and they limit how many plans we remember.
        (int, int) GetKey(SplitPlan plan) =>
            ((int)Math.Min(plan.FirstSubtotal, first.MinimumOrderValue),
             (int)Math.Min(plan.SecondSubtotal, second.MinimumOrderValue));
    }

    private record SplitPlan(
        decimal FirstSubtotal, decimal SecondSubtotal,
        ImmutableList<CartLine> FirstLines, ImmutableList<CartLine> SecondLines)
    {
        public decimal ItemsTotal => FirstSubtotal + SecondSubtotal;
    }
}
