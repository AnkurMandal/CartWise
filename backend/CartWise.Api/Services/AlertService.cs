using CartWise.Api.Dtos;
using CartWise.Api.Entities;
using CartWise.Api.Exceptions;
using CartWise.Api.Repositories;

namespace CartWise.Api.Services;

/// <summary>What users can do with their alerts. AlertCheckJob decides when an alert fires.</summary>
public class AlertService(
    IAlertRepository alerts,
    INotificationRepository notifications,
    IItemRepository items) : IAlertService
{
    private const int NotificationsToShow = 20;

    public async Task<List<AlertDto>> GetAlertsAsync(int userId)
    {
        var active = await alerts.GetActiveForUserAsync(userId);
        return active
            .Select(a => new AlertDto(a.Id, a.ItemId, a.Item.Name, a.Item.Unit, a.Pincode, a.TargetPrice))
            .ToList();
    }

    /// <summary>Adds an alert. If the user already watches this item here, changes the target price instead.</summary>
    public async Task SaveAlertAsync(int userId, SaveAlertRequest request)
    {
        if (!await items.ExistsAsync(request.ItemId))
            throw new NotFoundException($"Item {request.ItemId} was not found.");

        var alert = await alerts.GetActiveAsync(userId, request.ItemId, request.Pincode);
        if (alert is null)
        {
            alert = new PriceAlert
            {
                UserId = userId,
                ItemId = request.ItemId,
                Pincode = request.Pincode,
                CreatedAt = DateTime.UtcNow
            };
            alerts.Add(alert);
        }

        alert.TargetPrice = request.TargetPrice;
        await alerts.SaveChangesAsync();
    }

    public async Task DeleteAlertAsync(int userId, int alertId)
    {
        var alert = await alerts.GetByIdAsync(alertId);

        // Same answer for "does not exist" and "belongs to someone else", so ids cannot be guessed.
        if (alert is null || alert.UserId != userId)
            throw new NotFoundException($"Alert {alertId} was not found.");

        alerts.Remove(alert);
        await alerts.SaveChangesAsync();
    }

    public async Task<List<NotificationDto>> GetNotificationsAsync(int userId)
    {
        var latest = await notifications.GetLatestAsync(userId, NotificationsToShow);
        return latest.Select(n => new NotificationDto(n.Id, n.Message, n.IsRead, n.CreatedAt)).ToList();
    }

    public Task MarkNotificationsReadAsync(int userId, int lastSeenId) =>
        notifications.MarkReadAsync(userId, lastSeenId);
}
