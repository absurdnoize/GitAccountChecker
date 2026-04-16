namespace GitAccountChecker.Models;

public class WatchedProcess
{
    public string DisplayName { get; set; } = string.Empty;
    /// <summary>Executable filename only, e.g. "rider64.exe"</summary>
    public string ExeName { get; set; } = string.Empty;

    public override string ToString() => $"{DisplayName} ({ExeName})";
}
