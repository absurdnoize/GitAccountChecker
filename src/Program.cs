using Microsoft.Toolkit.Uwp.Notifications;

namespace GitAccountChecker;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        App.Log("=== Process started ===");

        // Handle unhandled exceptions
        Application.ThreadException += (_, e) =>
        {
            App.Log($"ThreadException: {e.Exception}");
            MessageBox.Show(e.Exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            App.Log($"UnhandledException: {e.ExceptionObject}");
        };

        // Single instance check
        var mutex = new System.Threading.Mutex(true, "GitAccountChecker_SingleInstance", out bool isNew);
        if (!isNew)
        {
            MessageBox.Show("Git Account Checker is already running in the system tray.",
                "Already running", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // Register toast click handler BEFORE app starts
        ToastNotificationManagerCompat.OnActivated += toastArgs =>
        {
            App.Log($"Toast activated: {toastArgs.Argument}");
        };

        ApplicationConfiguration.Initialize();
        App.Log("Starting ApplicationContext...");
        Application.Run(new App());

        GC.KeepAlive(mutex);
    }
}
