namespace Notification_App.Services;

public class NotificationService
{
    private readonly NotificationConfig _config;

    public NotificationService(NotificationConfig config)
    {
        _config = config;
    }

    public Task<List<string>> GetNotificationsAsync(int? numberOfNotifications = null)
    {
        int count = numberOfNotifications ?? _config.DefaultNumberOfNotifications;

        var notifications = Enumerable.Range(1, count)
            .Select(i => $"Notification #{i}: System event logged at {DateTime.Now.AddMinutes(-i):hh:mm tt}")
            .ToList();

        return Task.FromResult(notifications);
    }

    public string GetCurrentStyle() => _config.NotificationStyle;
}