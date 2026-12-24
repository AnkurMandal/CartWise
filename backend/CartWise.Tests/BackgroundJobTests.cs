using CartWise.Api.BackgroundJobs;
using CartWise.Api.Data;
using CartWise.Api.Entities;
using CartWise.Api.Repositories;
using CartWise.Api.Services.PriceProviders;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Tests;

/// <summary>Runs the real jobs and repositories against an in-memory database.</summary>
public class BackgroundJobTests
{
    private const string Bengaluru = "560001";
    private const string Delhi = "110001";
    private static readonly DateOnly Today = new(2026, 1, 15);

    // xUnit creates a new instance of this class for every test, so each test gets an empty database.
    private readonly AppDbContext _db = new(
        new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private readonly Store _alpha = new() { Name = "Alpha" };
    private readonly Store _beta = new() { Name = "Beta" };
    private readonly Item _onion = new() { Name = "Onion", Unit = "1 kg", Category = new Category { Name = "Vegetables" } };
    private readonly User _user = new() { Name = "Asha", Email = "asha@example.com" };

    public BackgroundJobTests()
    {
        _db.AddRange(_alpha, _beta, _onion, _user);
        _db.SaveChanges();
    }

    // ---------- Alerts ----------

    [Theory]
    [InlineData(29.99, true)]
    [InlineData(30, false)] // "below the target" does not include the target itself
    [InlineData(31, false)]
    public async Task Alert_fires_only_when_the_price_is_below_the_target(decimal price, bool shouldFire)
    {
        AddPrice(_alpha, Bengaluru, price);
        var alert = AddAlert(Bengaluru, target: 30);

        await RunAlertCheck();

        Assert.Equal(shouldFire ? 1 : 0, _db.Notifications.Count());
        Assert.Equal(!shouldFire, alert.IsActive);
    }

    [Fact]
    public async Task Alert_names_the_cheapest_store()
    {
        AddPrice(_alpha, Bengaluru, 28);
        AddPrice(_beta, Bengaluru, 25);
        AddAlert(Bengaluru, target: 30);

        await RunAlertCheck();

        var notification = _db.Notifications.Single();
        Assert.Equal(_user.Id, notification.UserId);
        Assert.Equal("Onion (1 kg) is now ₹25 at Beta (560001). Your target was ₹30.", notification.Message);
    }

    [Fact]
    public async Task Alert_fires_only_once()
    {
        AddPrice(_alpha, Bengaluru, 20);
        AddAlert(Bengaluru, target: 30);

        await RunAlertCheck();
        await RunAlertCheck();

        Assert.Equal(1, _db.Notifications.Count());
    }

    [Fact]
    public async Task Alert_ignores_prices_at_other_pincodes()
    {
        AddPrice(_alpha, Delhi, 20);
        AddPrice(_alpha, Bengaluru, 40);
        AddAlert(Bengaluru, target: 30);

        await RunAlertCheck();

        Assert.Empty(_db.Notifications);
    }

    [Fact]
    public async Task Alert_waits_when_no_store_sells_the_item()
    {
        var alert = AddAlert(Bengaluru, target: 30);

        await RunAlertCheck();

        Assert.Empty(_db.Notifications);
        Assert.True(alert.IsActive);
    }

    // ---------- Daily price snapshot ----------

    [Fact]
    public async Task Snapshot_saves_one_row_per_store_and_pincode()
    {
        AddPrice(_alpha, Bengaluru, 30);
        AddPrice(_beta, Bengaluru, 32);
        AddPrice(_alpha, Delhi, 35);

        await RunSnapshot(Today);

        Assert.Equal([30, 32, 35], _db.PriceHistories.Select(h => h.Amount).OrderBy(a => a));
        Assert.All(_db.PriceHistories, h => Assert.Equal(Today, h.Date));
    }

    [Fact]
    public async Task Snapshot_updates_todays_row_instead_of_adding_another()
    {
        var price = AddPrice(_alpha, Bengaluru, 30);
        await RunSnapshot(Today);

        price.Amount = 27;
        _db.SaveChanges();
        await RunSnapshot(Today);

        Assert.Equal(27, _db.PriceHistories.Single().Amount);
    }

    [Fact]
    public async Task Snapshot_keeps_the_prices_of_earlier_days()
    {
        var price = AddPrice(_alpha, Bengaluru, 30);
        await RunSnapshot(Today);

        price.Amount = 27;
        _db.SaveChanges();
        await RunSnapshot(Today.AddDays(1));

        Assert.Equal([30, 27], _db.PriceHistories.OrderBy(h => h.Date).Select(h => h.Amount));
    }

    private Task RunAlertCheck() => new AlertCheckJob(
        new AlertRepository(_db), new NotificationRepository(_db), new CatalogRepository(_db),
        new DatabasePriceProvider(new PriceRepository(_db))).RunAsync();

    private Task RunSnapshot(DateOnly date) => new PriceSnapshotJob(
        new DatabasePriceProvider(new PriceRepository(_db)), new PriceRepository(_db),
        new ItemRepository(_db), new PriceHistoryRepository(_db)).RunAsync(date);

    private Price AddPrice(Store store, string pincode, decimal amount)
    {
        var price = new Price { Item = _onion, Store = store, Pincode = pincode, Amount = amount };
        _db.Add(price);
        _db.SaveChanges();
        return price;
    }

    private PriceAlert AddAlert(string pincode, decimal target)
    {
        var alert = new PriceAlert { User = _user, Item = _onion, Pincode = pincode, TargetPrice = target };
        _db.Add(alert);
        _db.SaveChanges();
        return alert;
    }
}
