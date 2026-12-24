using CartWise.Api.Entities;

namespace CartWise.Api.Repositories;

public interface INotificationRepository
{
    /// <summary>The user's latest notifications, newest first.</summary>
    Task<List<Notification>> GetLatestAsync(int userId, int count);

    Task MarkReadAsync(int userId, int lastSeenId);
    void Add(Notification notification);
}
