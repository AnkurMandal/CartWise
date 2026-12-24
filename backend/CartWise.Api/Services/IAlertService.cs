using CartWise.Api.Dtos;

namespace CartWise.Api.Services;

public interface IAlertService
{
    Task<List<AlertDto>> GetAlertsAsync(int userId);
    Task SaveAlertAsync(int userId, SaveAlertRequest request);
    Task DeleteAlertAsync(int userId, int alertId);
    Task<List<NotificationDto>> GetNotificationsAsync(int userId);
    Task MarkNotificationsReadAsync(int userId, int lastSeenId);
}
