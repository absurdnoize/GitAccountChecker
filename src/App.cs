using GitAccountChecker.Models;
using GitAccountChecker.Forms;

namespace GitAccountChecker;

public class App : ApplicationContext
{
    NotifyIcon _tray = null!;
    ProcessWatcher? _watcher;
    AppSettings _settings = null!;
    Form _invoker = null!;

    static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GitAccountChecker", "app.log");

    public App()
    {
        // Hidden form for cross-thread BeginInvoke
        _invoker = new Form { Width = 1, Height = 1, Opacity = 0, ShowInTaskbar = false, FormBorderStyle = FormBorderStyle.None };
        _invoker.Show();
        _invoker.Hide();

        try
        {
            Log("App starting...");
            _settings = AccountStore.Load();
            InitTray();
            Log("Tray initialized.");
            InitWatcher();
            Log("Watcher started.");
        }
        catch (Exception ex)
        {
            Log($"FATAL: {ex}");
            MessageBox.Show($"Git Account Checker failed to start:\n\n{ex.Message}",
                "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.Exit();
        }
    }

    public static void Log(string msg)
    {
        try { Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!); File.AppendAllText(LogPath, $"[{DateTime.Now:HH:mm:ss}] {msg}\n"); }
        catch { }
    }

    // ── Tray ─────────────────────────────────────────────────────────────────

    void InitTray()
    {
        Icon icon;
        try
        {
            using var s = typeof(App).Assembly.GetManifestResourceStream("GitAccountChecker.Resources.icon.ico");
            icon = s != null ? new Icon(s) : SystemIcons.Shield;
        }
        catch { icon = SystemIcons.Shield; }

        _tray = new NotifyIcon { Icon = icon, Visible = true, Text = "Git Account Checker" };

        // ── Single context menu ───────────────────────────────────────────────
        var menu = new ContextMenuStrip();
        menu.BackColor  = Color.FromArgb(20, 20, 32);
        menu.ForeColor  = Color.FromArgb(210, 210, 235);
        menu.Font       = new Font("Segoe UI", 9.5f);
        menu.RenderMode = ToolStripRenderMode.System;

        var itemIdentity = new ToolStripMenuItem("Loading...") { Enabled = false };
        var itemSettings = new ToolStripMenuItem("⚙  Settings");
        var itemExit     = new ToolStripMenuItem("✕  Exit");

        itemSettings.Click += (_, __) => OpenSettings();
        itemExit.Click     += (_, __) => ExitApp();

        menu.Items.Add(itemIdentity);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(itemSettings);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(itemExit);

        menu.Opening += (_, __) =>
        {
            var cur = GitHelper.GetCurrentUser();
            itemIdentity.Text = cur != null ? $"⬡  {cur.Email}" : "⬡  No identity set";
            UpdateTooltip(cur);
        };

        _tray.ContextMenuStrip = menu;
        _tray.DoubleClick      += (_, __) => OpenSettings();

        UpdateTooltip(GitHelper.GetCurrentUser());
    }

    void UpdateTooltip(GitAccount? cur)
    {
        try
        {
            var t = cur != null ? $"Git: {cur.Email}" : "Git Account Checker";
            _tray.Text = t.Length > 63 ? t[..63] : t;
        }
        catch { }
    }

    // ── Watcher ───────────────────────────────────────────────────────────────

    void InitWatcher()
    {
        _watcher = new ProcessWatcher(_settings);
        _watcher.ProcessLaunched += p => OnProcessEvent(p, "launched");
        _watcher.ProcessFocused  += p => OnProcessEvent(p, "focused");
        _watcher.Start();
    }

    void OnProcessEvent(WatchedProcess process, string verb)
    {
        Log($"Event: {process.DisplayName} {verb}");
        var user = GitHelper.GetCurrentUser();
        var email = user?.Email ?? "No identity configured";
        var title = $"{process.DisplayName} {verb}";

        _invoker.BeginInvoke(() =>
        {
            try
            {
                TrayPopup.Show(title, email, _settings.PopupDurationSeconds, (_, __) => OpenSettings());
                Log($"Popup shown: {title}");
            }
            catch (Exception ex) { Log($"Popup FAILED: {ex.Message}"); }
        });
    }

    // ── Settings ──────────────────────────────────────────────────────────────

    SettingsForm? _settingsForm;

    void OpenSettings(int tab = 0)
    {
        if (_settingsForm != null && !_settingsForm.IsDisposed)
        {
            _settingsForm.BringToFront();
            _settingsForm.Activate();
            return;
        }

        _settingsForm = new SettingsForm(_settings);
        _settingsForm.FormClosed += (_, __) =>
        {
            _settings = AccountStore.Load();
            _watcher?.UpdateSettings(_settings);
            UpdateTooltip(GitHelper.GetCurrentUser());
            _settingsForm = null;
        };
        _settingsForm.Show();
        _settingsForm.Activate();
    }

    // ── Exit ──────────────────────────────────────────────────────────────────

    void ExitApp()
    {
        Log("Exiting.");
        _watcher?.Stop();
        _watcher?.Dispose();
        _tray.Visible = false;
        _tray.Dispose();
        Application.Exit();
    }
}
