namespace CartWise.Api.BackgroundJobs;

/// <summary>Runs in the background while the API is running. Saves today's prices, then checks the alerts.</summary>
public class PriceMonitorWorker(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<PriceMonitorWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromSeconds(configuration.GetValue("PriceMonitor:IntervalSeconds", 3600));
        using var timer = new PeriodicTimer(interval);

        try
        {
            do
            {
                await RunOnceAsync();
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // The API is shutting down.
        }
    }

    private async Task RunOnceAsync()
    {
        try
        {
            // This worker lives as long as the app, but a DbContext should be short-lived.
            // So every run gets its own scope, just like every web request does.
            using var scope = scopeFactory.CreateScope();

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            await scope.ServiceProvider.GetRequiredService<PriceSnapshotJob>().RunAsync(today);
            await scope.ServiceProvider.GetRequiredService<AlertCheckJob>().RunAsync();
        }
        catch (Exception ex)
        {
            // An unhandled error here would stop the whole API. Log it and try again next time.
            logger.LogError(ex, "Price monitor run failed.");
        }
    }
}
