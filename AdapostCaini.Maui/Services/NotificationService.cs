using Plugin.LocalNotification;

namespace AdapostCaini.Maui.Services;

public static class NotificationService
{
    private static IDispatcherTimer? _timer;

    public static async Task ScheduleOneDayBeforeAsync(string title, string message, DateTime eventTime)
    {
        var notifyAt = eventTime.AddDays(-1);

        if (notifyAt <= DateTime.Now)
            notifyAt = DateTime.Now.AddSeconds(5);

        try
        {
            var request = new NotificationRequest
            {
                Title = title,
                Description = message,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = notifyAt
                }
            };

            await LocalNotificationCenter.Current.Show(request);
        }
        catch
        {
            ScheduleInAppAlert(title, message, notifyAt);
        }
    }

    private static void ScheduleInAppAlert(string title, string message, DateTime notifyAt)
    {
        var delay = notifyAt - DateTime.Now;
        if (delay < TimeSpan.Zero) delay = TimeSpan.FromSeconds(1);

        _timer?.Stop();
        _timer = Application.Current?.Dispatcher.CreateTimer();
        if (_timer == null) return;

        _timer.Interval = delay;
        _timer.IsRepeating = false;
        _timer.Tick += async (s, e) =>
        {
            _timer?.Stop();
            _timer = null;

            try
            {
                if (Application.Current?.MainPage != null)
                    await Application.Current.MainPage.DisplayAlert(title, message, "OK");
            }
            catch
            {
            }
        };
        _timer.Start();
    }
}
