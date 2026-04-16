namespace GitAccountChecker.Models;

public class AppSettings
{
    public bool NotifyOnLaunch { get; set; } = true;
    public bool NotifyOnFocus { get; set; } = false;
    /// <summary>Seconds to suppress repeated focus notifications for the same process.</summary>
    public int FocusCooldownSeconds { get; set; } = 30;
    /// <summary>How long the popup stays visible, in seconds.</summary>
    public int PopupDurationSeconds { get; set; } = 5;
    public List<WatchedProcess> WatchedProcesses { get; set; } = new();
    public List<GitAccount> Accounts { get; set; } = new();

}
