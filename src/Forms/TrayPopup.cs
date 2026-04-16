namespace GitAccountChecker.Forms;

/// <summary>
/// Compact self-dismissing popup near the tray showing only a git icon + email.
/// Clicking it opens Settings.
/// </summary>
public class TrayPopup : Form
{
    readonly Color Bg     = Color.FromArgb(20, 20, 32);
    readonly Color Accent = Color.FromArgb(88, 130, 255);
    readonly Color Green  = Color.FromArgb(80, 220, 140);
    readonly Color FgText   = Color.FromArgb(220, 220, 240);
    readonly Color Muted  = Color.FromArgb(110, 110, 150);
    readonly Color Border = Color.FromArgb(50, 50, 78);

    System.Windows.Forms.Timer _timer = null!;
    int _remaining, _totalMs;
    Panel _progress = null!;
    const int W = 280, H = 68;

    public event EventHandler? Clicked;

    public static void Show(string appName, string email, int durationSeconds = 5, EventHandler? onClick = null)
    {
        var p = new TrayPopup(appName, email, durationSeconds);
        if (onClick != null) p.Clicked += onClick;
        p.Show();
    }

    TrayPopup(string appName, string email, int durationSeconds)
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar   = false;
        TopMost         = true;
        StartPosition   = FormStartPosition.Manual;  // Must be set before Location
        _remaining = durationSeconds * 1000;
        _totalMs   = _remaining;
        Width = W; Height = H;
        BackColor = Bg;

        // Position bottom-right above taskbar
        var wa = Screen.PrimaryScreen!.WorkingArea;
        Location = new Point(wa.Right - W - 14, wa.Bottom - H - 14);

        // Left color strip
        Controls.Add(new Panel { Width = 4, Dock = DockStyle.Left, BackColor = Accent });

        // Content
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Bg, Padding = new Padding(12, 10, 10, 8), Cursor = Cursors.Hand };
        panel.Click += (_, __) => { Clicked?.Invoke(this, EventArgs.Empty); Close(); };
        Controls.Add(panel);

        // Git logo icon (custom-painted diamond)
        var icon = new Panel
        {
            Width = 40, Height = 40, Top = 6, Left = 8,
            BackColor = Bg, Cursor = Cursors.Hand
        };
        icon.Paint += (_, e) => DrawGitLogo(e.Graphics, icon.Width, icon.Height);
        icon.Click += (_, __) => { Clicked?.Invoke(this, EventArgs.Empty); Close(); };
        panel.Controls.Add(icon);

        // Text stack
        var txtPanel = new Panel { Left = 52, Top = 8, Width = W - 80, Height = 50, BackColor = Bg, Cursor = Cursors.Hand };
        txtPanel.Click += (_, __) => { Clicked?.Invoke(this, EventArgs.Empty); Close(); };
        panel.Controls.Add(txtPanel);

        var lblApp = new Label
        {
            Text = appName,
            Font = new Font("Segoe UI", 7.5f),
            ForeColor = Muted, AutoSize = false,
            Width = txtPanel.Width, Height = 16, Top = 0,
            AutoEllipsis = true
        };
        txtPanel.Controls.Add(lblApp);

        var lblEmail = new Label
        {
            Text = email,
            Font = new Font("Segoe UI Semibold", 10.5f),
            ForeColor = Green, AutoSize = false,
            Width = txtPanel.Width, Height = 22, Top = 16,
            AutoEllipsis = true
        };
        txtPanel.Controls.Add(lblEmail);

        var lblHint = new Label
        {
            Text = "Click to switch account",
            Font = new Font("Segoe UI", 7.5f),
            ForeColor = Color.FromArgb(70, 80, 120),
            AutoSize = false, Width = txtPanel.Width, Height = 14, Top = 36,
            AutoEllipsis = true
        };
        txtPanel.Controls.Add(lblHint);

        // Progress bar
        _progress = new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = Accent, Width = W };
        Controls.Add(_progress);

        // Border paint
        Paint += (_, e) =>
        {
            using var pen = new Pen(Border, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        };

        // Timer
        _timer = new System.Windows.Forms.Timer { Interval = 50 };
        _timer.Tick += Tick;
        _timer.Start();

        Opacity = 0;
        Shown += async (_, __) => { for (double o = 0; o < 1; o += 0.12) { Opacity = o; await Task.Delay(12); } Opacity = 1; };
    }

    async void Tick(object? s, EventArgs e)
    {
        _remaining -= 50;
        if (IsDisposed) return;
        _progress.Width = Math.Max(0, (int)((double)_remaining / _totalMs * (W - 4)));
        if (_remaining <= 0)
        {
            _timer.Stop();
            for (double o = 1; o >= 0; o -= 0.12) { if (IsDisposed) return; Opacity = o; await Task.Delay(12); }
            if (!IsDisposed) Close();
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e) { _timer?.Stop(); _timer?.Dispose(); base.OnFormClosed(e); }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW
            cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
            return cp;
        }
    }



    // ── Git logo painter ──────────────────────────────────────────────────────
    // Draws a simplified Git logo: orange rounded square rotated 45° + white branch dots.
    internal static void DrawGitLogo(Graphics g, int w, int h)
    {
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // Git brand orange
        using var fill = new SolidBrush(Color.FromArgb(240, 80, 50));
        using var white = new SolidBrush(Color.White);
        using var pen   = new Pen(Color.White, 1.8f);

        int cx = w / 2, cy = h / 2;
        int r  = Math.Min(w, h) / 2 - 2;

        // Rounded diamond: rotate graphics 45° around center then draw a rounded rect
        g.TranslateTransform(cx, cy);
        g.RotateTransform(45f);

        int s = (int)(r * 1.38f);   // side of the square that, when rotated 45°, fits in r
        int b = Math.Max(3, s / 4); // corner radius
        DrawRoundedRect(g, fill, -s / 2, -s / 2, s, s, b);

        g.ResetTransform();

        // White branch lines
        // Center node
        g.FillEllipse(white, cx - 3, cy - 3, 6, 6);
        // Upper-left branch
        g.DrawLine(pen, cx - 2, cy - 2,  cx - 8, cy - 8);
        g.FillEllipse(white, cx - 11, cy - 11, 5, 5);
        // Right branch
        g.DrawLine(pen, cx + 2, cy,     cx + 8, cy);
        g.FillEllipse(white, cx + 8,   cy - 2,  5, 5);
    }

    static void DrawRoundedRect(Graphics g, Brush b, int x, int y, int w, int h, int radius)
    {
        using var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddArc(x, y, radius * 2, radius * 2, 180, 90);
        path.AddArc(x + w - radius * 2, y, radius * 2, radius * 2, 270, 90);
        path.AddArc(x + w - radius * 2, y + h - radius * 2, radius * 2, radius * 2, 0, 90);
        path.AddArc(x, y + h - radius * 2, radius * 2, radius * 2, 90, 90);
        path.CloseFigure();
        g.FillPath(b, path);
    }
}

