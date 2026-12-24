using CartWise.Api.Data;
using CartWise.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Repositories;

public class NotificationRepository(AppDbContext db) : INotificationRepository
{
    public Task<List<Notification>> GetLatestAsync(int userId, int count) =>
        db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.Id)
            .Take(count)
            .ToListAsync();

    // One UPDATE statement, without loading the rows first.
    public Task MarkReadAsync(int userId, int lastSeenId) =>
        db.Notifications
            .Where(n => n.UserId == userId && n.Id <= lastSeenId && !n.IsRead)
            .ExecuteUpdateAsync(update => update.SetProperty(n => n.IsRead, true));

    public void Add(Notification notification) => db.Notifications.Add(notification);
}
