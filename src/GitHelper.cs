using System.Diagnostics;
using GitAccountChecker.Models;

namespace GitAccountChecker;

public static class GitHelper
{
    /// <summary>Returns the current global git user, or null if git isn't available.</summary>
    public static GitAccount? GetCurrentUser()
    {
        try
        {
            var name = RunGit("config --global user.name").Trim();
            var email = RunGit("config --global user.email").Trim();
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(email))
                return null;
            return new GitAccount { Label = "Current", Name = name, Email = email };
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Applies name and email to global git config.</summary>
    public static bool SetUser(GitAccount account)
    {
        try
        {
            RunGit($"config --global user.name \"{account.Name}\"");
            RunGit($"config --global user.email \"{account.Email}\"");
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string RunGit(string arguments)
    {
        var psi = new ProcessStartInfo("git", arguments)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var proc = Process.Start(psi)
            ?? throw new InvalidOperationException("Could not start git process.");
        var output = proc.StandardOutput.ReadToEnd();
        proc.WaitForExit(5000);
        return output;
    }
}
