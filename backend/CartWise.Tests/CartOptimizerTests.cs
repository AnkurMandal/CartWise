using CartWise.Api.Dtos;
using CartWise.Api.Entities;
using CartWise.Api.Services;
using CartWise.Api.Services.PriceProviders;

namespace CartWise.Tests;

public class CartOptimizerTests
{
    // Both stores charge 20 for delivery, plus 15 when the cart is below 100.
    private readonly Store _alpha = CreateStore(1, "Alpha");
    private readonly Store _beta = CreateStore(2, "Beta");

    private readonly CartLine _rice = new(1, "Rice", "1 kg", 1);
    private readonly CartLine _milk = new(2, "Milk", "500 ml", 1);
    private readonly CartLine _salt = new(3, "Salt", "1 kg", 1);

    // ---------- (a) Cheapest store for each item ----------

    [Fact]
    public void Item_shows_the_store_with_the_lowest_price()
    {
        var result = CartOptimizer.Compare([_rice], [_alpha, _beta], [Price(_alpha, _rice, 90), Price(_beta, _rice, 80)]);

        Assert.Equal(80, result.Items[0].LowestPrice);
        Assert.Equal(["Beta"], result.Items[0].CheapestStores);
    }

    [Fact]
    public void Item_shows_both_stores_when_they_tie()
    {
        var result = CartOptimizer.Compare([_rice], [_alpha, _beta], [Price(_alpha, _rice, 80), Price(_beta, _rice, 80)]);

        Assert.Equal(["Alpha", "Beta"], result.Items[0].CheapestStores);
    }

    // ---------- (b) Cheapest single store, with fees ----------

    [Theory]
    [InlineData(99, 15, 134)]  // below the minimum: 99 + 20 delivery + 15 small-cart fee
    [InlineData(100, 0, 120)]  // exactly the minimum: no small-cart fee
    [InlineData(101, 0, 121)]
    public void Small_cart_fee_applies_only_below_the_minimum(decimal price, decimal expectedFee, decimal expectedTotal)
    {
        var order = CartOptimizer.Compare([_rice], [_alpha], [Price(_alpha, _rice, price)]).BestSingleStore!;

        Assert.Equal(expectedFee, order.SmallCartFee);
        Assert.Equal(expectedTotal, order.Total);
    }

    [Fact]
    public void Quantity_is_multiplied_into_the_total()
    {
        var threeRice = _rice with { Quantity = 3 };

        var order = CartOptimizer.Compare([threeRice], [_alpha], [Price(_alpha, _rice, 50)]).BestSingleStore!;

        Assert.Equal(150, order.Subtotal);
        Assert.Equal(170, order.Total);
    }

    [Fact]
    public void Fees_can_make_the_store_with_cheaper_items_more_expensive()
    {
        _beta.DeliveryFee = 50;

        var result = CartOptimizer.Compare([_rice], [_alpha, _beta], [Price(_alpha, _rice, 110), Price(_beta, _rice, 100)]);

        Assert.Equal(["Beta"], result.Items[0].CheapestStores);   // the item is cheaper in Beta
        Assert.Equal("Alpha", result.BestSingleStore!.StoreName); // but 110 + 20 beats 100 + 50
    }

    [Fact]
    public void Store_that_misses_an_item_is_never_the_best_single_store()
    {
        var result = CartOptimizer.Compare([_rice, _milk], [_alpha, _beta],
        [
            Price(_alpha, _rice, 10), // cheap, but Alpha has no milk
            Price(_beta, _rice, 200), Price(_beta, _milk, 30)
        ]);

        Assert.Equal("Beta", result.BestSingleStore!.StoreName);
        Assert.Equal(["Milk"], result.StoreOptions.Single(o => o.StoreName == "Alpha").MissingItems);
    }

    [Fact]
    public void Item_that_no_store_sells_is_left_out_of_the_totals()
    {
        var result = CartOptimizer.Compare([_rice, _milk], [_alpha], [Price(_alpha, _rice, 100)]);

        Assert.Null(result.Items.Single(i => i.Name == "Milk").LowestPrice);
        Assert.Equal(120, result.BestSingleStore!.Total);
        Assert.Empty(result.BestSingleStore.MissingItems);
    }

    [Fact]
    public void Empty_list_gives_an_empty_result()
    {
        var result = CartOptimizer.Compare([], [_alpha, _beta], []);

        Assert.Empty(result.Items);
        Assert.Empty(result.StoreOptions);
        Assert.Null(result.BestSingleStore);
        Assert.Null(result.BestSplit);
    }

    // ---------- (c) Best split across two stores ----------

    [Fact]
    public void Split_is_suggested_when_it_saves_money_after_fees()
    {
        var result = CartOptimizer.Compare([_rice, _milk], [_alpha, _beta],
        [
            Price(_alpha, _rice, 100), Price(_beta, _rice, 200),
            Price(_alpha, _milk, 200), Price(_beta, _milk, 100)
        ]);

        // One store: 300 + 20 = 320. Split: (100 + 20) + (100 + 20) = 240.
        Assert.Equal(320, result.BestSingleStore!.Total);
        Assert.Equal(240, result.BestSplit!.Total);
        Assert.Equal(80, result.BestSplit.Savings);
        Assert.Equal(["Rice", "Milk"], result.BestSplit.Orders.Select(o => o.Lines.Single().Name));
    }

    [Fact]
    public void Split_is_not_suggested_when_the_second_delivery_fee_cancels_the_saving()
    {
        var result = CartOptimizer.Compare([_rice, _milk], [_alpha, _beta],
        [
            Price(_alpha, _rice, 100), Price(_beta, _rice, 110),
            Price(_alpha, _milk, 110), Price(_beta, _milk, 100)
        ]);

        Assert.Null(result.BestSplit); // saves 10 on items but costs 20 more for delivery
    }

    [Fact]
    public void Split_is_not_suggested_when_it_only_matches_the_single_store()
    {
        var result = CartOptimizer.Compare([_rice, _milk], [_alpha, _beta],
        [
            Price(_alpha, _rice, 100), Price(_beta, _rice, 120),
            Price(_alpha, _milk, 120), Price(_beta, _milk, 100)
        ]);

        Assert.Null(result.BestSplit); // 220 + 20 = 240 in one store, and also 240 when split
    }

    [Fact]
    public void Split_moves_an_item_to_avoid_the_small_cart_fee()
    {
        var result = CartOptimizer.Compare([_rice, _milk, _salt], [_alpha, _beta],
        [
            Price(_alpha, _rice, 95), Price(_beta, _rice, 300),
            Price(_alpha, _milk, 300), Price(_beta, _milk, 100),
            Price(_alpha, _salt, 12), Price(_beta, _salt, 10)
        ]);

        // Salt is 2 cheaper in Beta, but buying it in Alpha lifts Alpha from 95 to 107 and avoids its fee of 15.
        var alphaOrder = result.BestSplit!.Orders.Single(o => o.StoreName == "Alpha");
        Assert.Equal(["Rice", "Salt"], alphaOrder.Lines.Select(l => l.Name));
        Assert.Equal(0, alphaOrder.SmallCartFee);
        Assert.Equal(247, result.BestSplit.Total); // (95 + 12 + 20) + (100 + 20)
    }

    [Fact]
    public void Split_is_the_only_option_when_no_store_sells_everything()
    {
        var result = CartOptimizer.Compare([_rice, _milk], [_alpha, _beta],
            [Price(_alpha, _rice, 100), Price(_beta, _milk, 100)]);

        Assert.Null(result.BestSingleStore);
        Assert.Equal(240, result.BestSplit!.Total);
        Assert.Null(result.BestSplit.Savings); // nothing to compare with
    }

    [Fact]
    public void Split_picks_the_best_pair_out_of_all_stores()
    {
        var gamma = CreateStore(3, "Gamma");

        var result = CartOptimizer.Compare([_rice, _milk], [_alpha, _beta, gamma],
        [
            Price(_alpha, _rice, 400), Price(_alpha, _milk, 400),
            Price(_beta, _rice, 100), Price(_beta, _milk, 400),
            Price(gamma, _rice, 400), Price(gamma, _milk, 100)
        ]);

        Assert.Equal(["Beta", "Gamma"], result.BestSplit!.Orders.Select(o => o.StoreName));
    }

    /// <summary>
    /// Checks the clever algorithm against a simple one that tries every combination.
    /// The brute-force version is too slow for real lists, but it is easy to trust.
    /// </summary>
    [Fact]
    public void Split_always_matches_brute_force_on_random_carts()
    {
        var random = new Random(7); // fixed seed, so a failure can be repeated
        var splitsFound = 0;

        for (var round = 0; round < 500; round++)
        {
            var stores = Enumerable.Range(1, 3).Select(id => new Store
            {
                Id = id,
                Name = $"Store {id}",
                DeliveryFee = random.Next(0, 15),
                SmallCartFee = random.Next(0, 40),
                MinimumOrderValue = random.Next(0, 200)
            }).ToList();

            var lines = Enumerable.Range(1, random.Next(1, 8))
                .Select(id => new CartLine(id, $"Item {id}", "1 pc", random.Next(1, 4)))
                .ToList();

            var prices = (
                from store in stores
                from line in lines
                where random.Next(10) > 0 // about 1 in 10 items is not sold in a store
                select Price(store, line, random.Next(10, 80))).ToList();

            var buyable = lines.Where(l => prices.Any(p => p.ItemId == l.ItemId)).ToList();
            var result = CartOptimizer.Compare(lines, stores, prices);

            var cheapestSplit = CheapestSplitByBruteForce(buyable, stores, prices);
            var single = result.BestSingleStore?.Total;
            var expected = cheapestSplit < (single ?? decimal.MaxValue) ? cheapestSplit : null;

            Assert.Equal(expected, result.BestSplit?.Total);
            if (expected is not null)
                splitsFound++;
        }

        Assert.InRange(splitsFound, 50, 450); // makes sure both outcomes were really tested
    }

    private static decimal? CheapestSplitByBruteForce(List<CartLine> lines, List<Store> stores, List<StorePrice> prices)
    {
        decimal? best = null;

        foreach (var first in stores)
        {
            foreach (var second in stores.Where(s => s.Id > first.Id))
            {
                // Each bit of the mask says which of the two stores one item is bought from.
                for (var mask = 1; mask < (1 << lines.Count) - 1; mask++)
                {
                    var firstTotal = OrderTotal(first, lines.Where((_, i) => (mask & (1 << i)) != 0), prices);
                    var secondTotal = OrderTotal(second, lines.Where((_, i) => (mask & (1 << i)) == 0), prices);
                    var total = firstTotal + secondTotal;

                    if (total is not null && (best is null || total < best))
                        best = total;
                }
            }
        }

        return best;
    }

    /// <summary>Returns null if the store does not sell one of the items.</summary>
    private static decimal? OrderTotal(Store store, IEnumerable<CartLine> lines, List<StorePrice> prices)
    {
        decimal? subtotal = 0;
        foreach (var line in lines)
            subtotal += prices.SingleOrDefault(p => p.StoreId == store.Id && p.ItemId == line.ItemId)?.Amount * line.Quantity;

        return subtotal + store.DeliveryFee + (subtotal < store.MinimumOrderValue ? store.SmallCartFee : 0);
    }

    private static Store CreateStore(int id, string name) =>
        new() { Id = id, Name = name, DeliveryFee = 20, SmallCartFee = 15, MinimumOrderValue = 100 };

    private static StorePrice Price(Store store, CartLine line, decimal amount) =>
        new(line.ItemId, store.Id, amount, DateTime.UnixEpoch);
}
