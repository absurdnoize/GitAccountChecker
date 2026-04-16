using Microsoft.Toolkit.Uwp.Notifications;
using GitAccountChecker.Models;

namespace GitAccountChecker;

public sealed class ToastService
{
    public static void ShowIdentityNotification(WatchedProcess process, GitAccount? user, string trigger)
    {
        try
        {
            var identity = user != null
                ? $"{user.Name}  •  {user.Email}"
                : "No git identity configured";

            var verb = trigger == "launch" ? "launched" : "focused";

            new ToastContentBuilder()
                .AddText($"Git Watcher — {process.DisplayName} {verb}")
                .AddText(identity)
                .AddButton(new ToastButton()
                    .SetContent("Switch Account")
                    .AddArgument("action", "switchAccount"))
                .AddButton(new ToastButton()
                    .SetContent("Dismiss")
                    .AddArgument("action", "dismiss"))
                .Show();

            App.Log($"Toast shown for {process.DisplayName} ({trigger})");
        }
        catch (Exception ex)
        {
            App.Log($"Toast FAILED: {ex.Message}");
        }
    }

    public static void ShowAccountSwitched(GitAccount account)
    {
        try
        {
            new ToastContentBuilder()
                .AddText("Git identity switched")
                .AddText($"{account.Name}  •  {account.Email}")
                .Show();
        }
        catch (Exception ex)
        {
            App.Log($"Toast (switch) FAILED: {ex.Message}");
        }
    }
}
