using System.Runtime.InteropServices;
using GitAccountChecker.Models;

namespace GitAccountChecker;

/// <summary>
/// Watches for process launches (via polling) and foreground focus changes (via GetForegroundWindow).
/// Does NOT require elevated privileges.
/// </summary>
public sealed class ProcessWatcher : IDisposable
{
    public event Action<WatchedProcess>? ProcessLaunched;
    public event Action<WatchedProcess>? ProcessFocused;

    private System.Threading.Timer? _launchTimer;
    private System.Threading.Timer? _focusTimer;

    private HashSet<int> _knownPids = new();
    private string _lastForegroundExe = string.Empty;
    private readonly Dictionary<string, DateTime> _focusCooldowns = new();

    private AppSettings _settings;

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    public ProcessWatcher(AppSettings settings)
    {
        _settings = settings;
    }

    public void UpdateSettings(AppSettings settings)
    {
        _settings = settings;
    }

    public void Start()
    {
        // Snapshot current running PIDs so we don't fire for already-running processes
        _knownPids = new HashSet<int>(
            System.Diagnostics.Process.GetProcesses().Select(p => p.Id));

        App.Log($"ProcessWatcher started. Watching: [{string.Join(", ", _settings.WatchedProcesses.Select(w => w.ExeName))}]");
        App.Log($"NotifyOnLaunch={_settings.NotifyOnLaunch}, NotifyOnFocus={_settings.NotifyOnFocus}");

        // Poll for new processes every 2 seconds (no admin needed)
        _launchTimer = new System.Threading.Timer(_ => PollLaunches(), null,
            TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(2));

        // Poll foreground window every 750ms
        _focusTimer = new System.Threading.Timer(_ => PollForeground(), null,
            TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(750));
    }

    public void Stop()
    {
        _launchTimer?.Dispose(); _launchTimer = null;
        _focusTimer?.Dispose();  _focusTimer  = null;
    }

    // ─── Launch Polling ───────────────────────────────────────────────────────

    private void PollLaunches()
    {
        if (!_settings.NotifyOnLaunch) return;

        try
        {
            var current = System.Diagnostics.Process.GetProcesses();
            var currentPids = new HashSet<int>(current.Select(p => p.Id));

            var newPids = currentPids.Except(_knownPids).ToList();
            _knownPids = currentPids;

            foreach (var pid in newPids)
            {
                try
                {
                    var proc = current.FirstOrDefault(p => p.Id == pid);
                    if (proc == null) continue;

                    // ProcessName doesn't include .exe — add it for matching
                    var exeName = proc.ProcessName + ".exe";
                    var match = FindMatch(exeName);
                    if (match != null)
                    {
                        App.Log($"Launch detected: {exeName}");
                        ProcessLaunched?.Invoke(match);
                    }
                }
                catch { }
            }
        }
        catch { }
    }

    // ─── Focus Polling ────────────────────────────────────────────────────────

    private void PollForeground()
    {
        if (!_settings.NotifyOnFocus) return;

        try
        {
            var hwnd = GetForegroundWindow();
            if (hwnd == IntPtr.Zero) return;

            GetWindowThreadProcessId(hwnd, out uint pid);
            if (pid == 0) return;

            var proc = System.Diagnostics.Process.GetProcessById((int)pid);

            // ProcessName is always available, no elevation needed
            var exeLower = (proc.ProcessName + ".exe").ToLowerInvariant();

            // Only fire when the foreground exe actually changes
            if (exeLower == _lastForegroundExe) return;
            _lastForegroundExe = exeLower;

            var match = FindMatch(exeLower);
            if (match == null) return;

            // Cooldown check
            var now = DateTime.UtcNow;
            if (_focusCooldowns.TryGetValue(exeLower, out var last) &&
                (now - last).TotalSeconds < _settings.FocusCooldownSeconds)
            {
                App.Log($"Focus cooldown active for {exeLower}, skipping.");
                return;
            }

            _focusCooldowns[exeLower] = now;
            App.Log($"Focus detected: {exeLower}");
            ProcessFocused?.Invoke(match);
        }
        catch { }
    }

    // ─── Helpers ─────────────────────────────────────────────────────────────

    private WatchedProcess? FindMatch(string rawExeName)
    {
        var lower = Path.GetFileName(rawExeName).ToLowerInvariant();
        return _settings.WatchedProcesses
            .FirstOrDefault(w => w.ExeName.ToLowerInvariant() == lower);
    }

    public void Dispose() => Stop();
}
