using System.Globalization;
using CartWise.Api.Entities;
using CartWise.Api.Repositories;
using CartWise.Api.Services.PriceProviders;

namespace CartWise.Api.BackgroundJobs;

/// <summary>Creates a notification for every alert whose item now costs less than the target price.</summary>
public class AlertCheckJob(
    IAlertRepository alerts,
    INotificationRepository notifications,
    ICatalogRepository catalog,
    IPriceProvider priceProvider)
{
    public async Task RunAsync()
    {
        var active = await alerts.GetActiveAsync();
        if (active.Count == 0)
            return;

        var storeNames = (await catalog.GetStoresAsync()).ToDictionary(s => s.Id, s => s.Name);

        // Group by pincode, so prices are loaded once per place and not once per alert.
        foreach (var group in active.GroupBy(a => a.Pincode))
        {
            var itemIds = group.Select(a => a.ItemId).Distinct().ToList();
            var pricesByItem = (await priceProvider.GetPricesAsync(itemIds, group.Key)).ToLookup(p => p.ItemId);

            foreach (var alert in group)
            {
                var cheapest = pricesByItem[alert.ItemId].MinBy(p => p.Amount);
                if (cheapest is null || cheapest.Amount >= alert.TargetPrice)
                    continue;

                notifications.Add(new Notification
                {
                    UserId = alert.UserId,
                    Message = $"{alert.Item.Name} ({alert.Item.Unit}) is now {Rupees(cheapest.Amount)} at " +
                              $"{storeNames[cheapest.StoreId]} ({alert.Pincode}). Your target was {Rupees(alert.TargetPrice)}.",
                    CreatedAt = DateTime.UtcNow
                });

                alert.IsActive = false; // fire only once
            }
        }

        // The notifications and the switched-off alerts share one DbContext, so they are saved
        // together in one transaction. A user can never get one without the other.
        await alerts.SaveChangesAsync();
    }

    private static string Rupees(decimal amount) => "₹" + amount.ToString("0.##", CultureInfo.InvariantCulture);
}
