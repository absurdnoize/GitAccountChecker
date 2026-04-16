using GitAccountChecker.Models;

namespace GitAccountChecker.Forms;

public class SettingsForm : Form
{
    // ── Design System ────────────────────────────────────────────────────────
    // Neutrals
    static readonly Color C_Base    = Color.FromArgb(10,  10,  18);   // deepest bg
    static readonly Color C_Surface = Color.FromArgb(16,  16,  28);   // card/panel bg
    static readonly Color C_Raised  = Color.FromArgb(22,  22,  38);   // elevated surface
    static readonly Color C_Overlay = Color.FromArgb(30,  30,  50);   // hover/selection overlay
    static readonly Color C_Border  = Color.FromArgb(38,  38,  62);   // subtle borders
    static readonly Color C_NavBg   = Color.FromArgb(13,  13,  22);   // sidebar bg

    // Typography
    static readonly Color C_TextPrimary = Color.FromArgb(228, 228, 245);  // main text
    static readonly Color C_TextMuted   = Color.FromArgb(110, 112, 145);  // secondary text
    static readonly Color C_TextDim     = Color.FromArgb(70,  72,  105);  // placeholder/hints

    // Accent colors — harmonious, not neon
    static readonly Color C_Blue    = Color.FromArgb(99,  135, 255);   // primary accent
    static readonly Color C_BlueHov = Color.FromArgb(119, 152, 255);   // hover
    static readonly Color C_Green   = Color.FromArgb(52,  211, 153);   // success
    static readonly Color C_Amber   = Color.FromArgb(251, 191, 57);    // warning
    static readonly Color C_Red     = Color.FromArgb(248, 100, 100);   // danger
    static readonly Color C_RedHov  = Color.FromArgb(255, 120, 120);   // danger hover

    // Nav accent line
    static readonly Color C_NavAccent = Color.FromArgb(99, 135, 255);

    AppSettings _settings;
    Panel _content = null!;
    Label[] _navBtns = null!;
    Panel[] _navRows  = null!;
    DataGridView _accGrid = null!, _procGrid = null!;
    CheckBox _chkLaunch = null!, _chkFocus = null!;
    NumericUpDown _nudCooldown = null!, _nudDuration = null!;
    int _tab = -1;

    public bool Saved { get; private set; }

    public SettingsForm(AppSettings settings)
    {
        _settings = settings;
        BuildShell();
        SwitchTab(0);
    }

    // ── Shell ─────────────────────────────────────────────────────────────────

    void BuildShell()
    {
        Text            = "Git Account Checker";
        Size            = new Size(820, 600);
        MinimumSize     = new Size(700, 480);
        StartPosition   = FormStartPosition.CenterScreen;
        BackColor       = C_Base;
        Font            = new Font("Segoe UI", 9.5f);
        FormBorderStyle = FormBorderStyle.Sizable;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = C_Base
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(root);

        // ── Header ──────────────────────────────────────────────────────────
        var header = new Panel { BackColor = C_Surface, Dock = DockStyle.Fill };
        // Bottom border on header
        header.Paint += (_, e) =>
        {
            using var pen = new Pen(C_Border, 1);
            e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
        };

        var hIconLbl = new Label
        {
            Text = "⚙", Font = new Font("Segoe UI", 16f),
            ForeColor = C_Blue, Width = 44,
            Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleCenter
        };
        var hTitle = new Label
        {
            Text = "Git Account Checker",
            Font = new Font("Segoe UI Semibold", 12.5f),
            ForeColor = C_TextPrimary,
            Dock = DockStyle.Left, Width = 230,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var cur = GitHelper.GetCurrentUser();
        var activePill = new Panel { Dock = DockStyle.Right, Width = 280, BackColor = C_Surface };
        activePill.Paint += (_, e) =>
        {
            var g   = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            // Dot
            using var dotBrush = new SolidBrush(cur != null ? C_Green : C_TextDim);
            g.FillEllipse(dotBrush, activePill.Width - 218, 22, 8, 8);
        };
        var hEmail = new Label
        {
            Text = cur != null ? cur.Email : "not configured",
            Font = new Font("Segoe UI", 9f),
            ForeColor = cur != null ? C_Green : C_TextDim,
            Dock = DockStyle.Right, Width = 230,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(0, 0, 20, 0)
        };
        activePill.Controls.Add(hEmail);

        header.Controls.Add(activePill);
        header.Controls.Add(hTitle);
        header.Controls.Add(hIconLbl);
        root.Controls.Add(header, 0, 0);

        // ── Body ─────────────────────────────────────────────────────────────
        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, RowCount = 1, ColumnCount = 2, BackColor = C_Base
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 172));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(body, 0, 1);

        // ── Nav sidebar ──────────────────────────────────────────────────────
        var navPanel = new Panel { Dock = DockStyle.Fill, BackColor = C_NavBg };
        navPanel.Paint += (_, e) =>
        {
            using var pen = new Pen(C_Border, 1);
            e.Graphics.DrawLine(pen, navPanel.Width - 1, 0, navPanel.Width - 1, navPanel.Height);
        };

        string[] navNames = { "  Accounts", "  Watched Apps", "  Notifications" };
        string[] navIcons = { "👤", "👁", "🔔" };
        _navBtns = new Label[navNames.Length];
        _navRows  = new Panel[navNames.Length];

        var navTop = new Panel { Dock = DockStyle.Top, Height = navNames.Length * 50, BackColor = C_NavBg };

        for (int i = 0; i < navNames.Length; i++)
        {
            int idx = i;
            var row = new Panel
            {
                Dock = DockStyle.Top, Height = 50, BackColor = C_NavBg, Cursor = Cursors.Hand
            };

            // Left accent bar
            var accent = new Panel { Width = 3, Dock = DockStyle.Left, BackColor = C_NavBg };

            var icon = new Label
            {
                Text = navIcons[i], Width = 36, Dock = DockStyle.Left,
                Font = new Font("Segoe UI", 11f),
                ForeColor = C_TextDim, TextAlign = ContentAlignment.MiddleCenter
            };

            var lbl = new Label
            {
                Text = navNames[i], Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5f), ForeColor = C_TextMuted,
                TextAlign = ContentAlignment.MiddleLeft, Cursor = Cursors.Hand
            };

            _navBtns[i] = lbl;
            _navRows[i]  = row;   // store by logical tab index
            row.Tag = new Control[] { accent, icon, lbl };

            void Click(object? s, EventArgs e2) => SwitchTab(idx);
            void Enter(object? s, EventArgs e2)
            {
                if (_tab == idx) return;
                row.BackColor = C_Overlay;
                icon.BackColor = C_Overlay;
                lbl.BackColor = C_Overlay;
            }
            void Leave(object? s, EventArgs e2)
            {
                if (_tab == idx) return;
                row.BackColor = C_NavBg;
                icon.BackColor = C_NavBg;
                lbl.BackColor = C_NavBg;
            }

            row.Click += Click; row.MouseEnter += Enter; row.MouseLeave += Leave;
            icon.Click += Click; icon.MouseEnter += Enter; icon.MouseLeave += Leave;
            lbl.Click  += Click; lbl.MouseEnter  += Enter; lbl.MouseLeave  += Leave;

            row.Controls.Add(lbl);
            row.Controls.Add(icon);
            row.Controls.Add(accent);
            navTop.Controls.Add(row);
        }

        // Reverse so they appear top-to-bottom (WinForms Dock=Top quirk)
        for (int i = navNames.Length - 1; i >= 0; i--)
            navTop.Controls.SetChildIndex(navTop.Controls.OfType<Panel>().ElementAt(navNames.Length - 1 - i), 0);

        var navVer = new Label
        {
            Text = "v1.0", Dock = DockStyle.Bottom, Height = 28,
            Font = new Font("Segoe UI", 7.5f), ForeColor = C_TextDim,
            TextAlign = ContentAlignment.MiddleCenter, BackColor = C_NavBg
        };
        navPanel.Controls.Add(navVer);
        navPanel.Controls.Add(navTop);

        // ── Content area ─────────────────────────────────────────────────────
        _content = new Panel { Dock = DockStyle.Fill, BackColor = C_Base };

        body.Controls.Add(navPanel, 0, 0);
        body.Controls.Add(_content, 1, 0);
    }

    // ── Tab switching ─────────────────────────────────────────────────────────

    void SwitchTab(int idx)
    {
        _tab = idx;

        // Update nav item styles using logical index → correct row mapping
        for (int i = 0; i < _navRows.Length; i++)
        {
            bool sel = i == idx;
            var row = _navRows[i];
            if (row.Tag is not Control[] parts) continue;
            var accent = parts[0]; var icon = parts[1]; var lbl = parts[2];

            row.BackColor   = sel ? C_Overlay : C_NavBg;
            icon.BackColor  = sel ? C_Overlay : C_NavBg;
            lbl.BackColor   = sel ? C_Overlay : C_NavBg;
            accent.BackColor = sel ? C_NavAccent : C_NavBg;
            icon.ForeColor  = sel ? C_Blue : C_TextDim;
            lbl.ForeColor   = sel ? C_TextPrimary : C_TextMuted;
            lbl.Font        = new Font("Segoe UI", 9.5f, sel ? FontStyle.Bold : FontStyle.Regular);
        }

        _content.Controls.Clear();
        switch (idx)
        {
            case 0: TabAccounts();  break;
            case 1: TabProcesses(); break;
            case 2: TabNotifs();    break;
        }
    }

    // ── Tab builder helper ────────────────────────────────────────────────────

    TableLayoutPanel TabLayout(params (SizeType t, float v)[] rows)
    {
        var tbl = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = rows.Length,
            BackColor = C_Base, Padding = new Padding(28, 22, 28, 22)
        };
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var (t, v) in rows) tbl.RowStyles.Add(new RowStyle(t, v));
        return tbl;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // TAB 0 – Accounts
    // ─────────────────────────────────────────────────────────────────────────

    void TabAccounts()
    {
        var cur = GitHelper.GetCurrentUser();

        // Identity card
        var card = new Panel { BackColor = Color.FromArgb(14, 24, 42), Dock = DockStyle.Fill };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(50, 90, 160), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };
        var dot = new Label
        {
            Text = "●", ForeColor = cur != null ? C_Green : C_TextDim,
            Font = new Font("Segoe UI", 8f), Width = 20,
            Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleCenter
        };
        var identity = new Label
        {
            Text = cur != null
                ? $"{cur.Name}  ·  {cur.Email}"
                : "No git identity — run: git config --global user.name",
            Font = new Font("Segoe UI", 10f, cur != null ? FontStyle.Bold : FontStyle.Italic),
            ForeColor = cur != null ? C_TextPrimary : C_TextMuted,
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0)
        };
        var tag = new Label
        {
            Text = "ACTIVE", ForeColor = C_Green,
            Font = new Font("Segoe UI", 7f, FontStyle.Bold),
            Width = 54, Dock = DockStyle.Right,
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = cur != null
        };
        card.Controls.Add(tag);
        card.Controls.Add(identity);
        card.Controls.Add(dot);

        // Button row — clear visual hierarchy: primary filled, others outlined
        var btnSwitch = BtnPrimary("⚡  Switch",  C_Blue);
        var btnAdd    = BtnOutline("＋  Add",     C_Blue);
        var btnEdit   = BtnOutline("✏  Edit",    C_TextMuted);
        var btnDel    = BtnOutline("🗑  Delete",  C_Red);
        btnSwitch.Click += (_, __) => AccSwitch();
        btnAdd.Click    += (_, __) => AccAdd();
        btnEdit.Click   += (_, __) => AccEdit();
        btnDel.Click    += (_, __) => AccDelete();
        var bar = BtnRow(btnSwitch, btnAdd, btnEdit, btnDel);

        // Grid
        _accGrid = MkGrid("Label/22", "Name/32", "Email/46");
        _accGrid.CellDoubleClick += (_, __) => AccEdit();
        RefreshAccGrid();

        var tbl = TabLayout(
            (SizeType.Absolute, 44),
            (SizeType.Absolute, 50),
            (SizeType.Percent,  100));
        tbl.Controls.Add(card,    0, 0);
        tbl.Controls.Add(bar,     0, 1);
        tbl.Controls.Add(_accGrid, 0, 2);
        _content.Controls.Add(tbl);
    }

    void RefreshAccGrid()
    {
        var cur = GitHelper.GetCurrentUser();
        _accGrid.Rows.Clear();
        foreach (var a in _settings.Accounts)
        {
            var isActive = cur != null &&
                           a.Name.Equals(cur.Name,  StringComparison.OrdinalIgnoreCase) &&
                           a.Email.Equals(cur.Email, StringComparison.OrdinalIgnoreCase);
            var label = isActive ? $"● {a.Label}" : $"  {a.Label}";
            _accGrid.Rows.Add(label, a.Name, a.Email);
            if (isActive)
            {
                var row = _accGrid.Rows[_accGrid.Rows.Count - 1];
                row.DefaultCellStyle.ForeColor  = C_Green;
                row.DefaultCellStyle.BackColor  = Color.FromArgb(12, 35, 28);
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(18, 50, 40);
                row.DefaultCellStyle.SelectionForeColor = C_Green;
                row.Cells[0].Style.ForeColor = C_Green;
            }
        }
    }

    GitAccount? AccSel()
    {
        if (_accGrid.SelectedRows.Count == 0) return null;
        var i = _accGrid.SelectedRows[0].Index;
        return i >= 0 && i < _settings.Accounts.Count ? _settings.Accounts[i] : null;
    }

    void AccSwitch()
    {
        var a = AccSel(); if (a == null) { Hint(); return; }
        if (GitHelper.SetUser(a)) SwitchTab(0);
        else MessageBox.Show("Failed — is git installed and in PATH?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    void AccAdd()
    {
        using var d = new AccountDialog(null);
        if (d.ShowDialog(this) != DialogResult.OK || d.Result == null) return;
        var s = AccountStore.Load(); s.Accounts.Add(d.Result);
        AccountStore.Save(s); _settings = s; RefreshAccGrid();
    }

    void AccEdit()
    {
        var a = AccSel(); if (a == null) { Hint(); return; }
        using var d = new AccountDialog(a);
        if (d.ShowDialog(this) != DialogResult.OK || d.Result == null) return;
        var s = AccountStore.Load();
        var i = s.Accounts.FindIndex(x => x.Id == a.Id);
        if (i >= 0) s.Accounts[i] = d.Result; else s.Accounts.Add(d.Result);
        AccountStore.Save(s); _settings = s; RefreshAccGrid();
    }

    void AccDelete()
    {
        var a = AccSel(); if (a == null) { Hint(); return; }
        if (MessageBox.Show($"Delete \"{a.Label}\"?", "Confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        var s = AccountStore.Load(); s.Accounts.RemoveAll(x => x.Id == a.Id);
        AccountStore.Save(s); _settings = s; RefreshAccGrid();
    }

    // ─────────────────────────────────────────────────────────────────────────
    // TAB 1 – Watched Apps
    // ─────────────────────────────────────────────────────────────────────────

    void TabProcesses()
    {
        var title = MkLabel("Watched Processes", new Font("Segoe UI Semibold", 14f), C_TextPrimary);
        var sub   = MkLabel("Show my identity when these apps launch or gain focus.", null, C_TextMuted);

        var btnRun = BtnPrimary("＋  From running", C_Blue); btnRun.Width = 148;
        var btnMan = BtnOutline("✎  Add manually",  C_TextMuted); btnMan.Width = 128;
        var btnRem = BtnOutline("🗑  Remove",        C_Red); btnRem.Width = 102;
        btnRun.Click += (_, __) => ProcFromRunning();
        btnMan.Click += (_, __) => ProcManually();
        btnRem.Click += (_, __) => ProcRemove();
        var bar = BtnRow(btnRun, btnMan, btnRem);

        _procGrid = MkGrid("App Name/42", "Executable/58");
        RefreshProcGrid();

        var tip = new Label
        {
            Text = "💡  Tip: Have Rider or GitHub Desktop open, then click \"＋ From running\" to pick it instantly.",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
            ForeColor = C_TextDim, BackColor = C_Base,
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true
        };

        var tbl = TabLayout(
            (SizeType.Absolute, 34),
            (SizeType.Absolute, 22),
            (SizeType.Absolute, 50),
            (SizeType.Absolute, 24),
            (SizeType.Percent,  100));
        tbl.Controls.Add(title,     0, 0);
        tbl.Controls.Add(sub,       0, 1);
        tbl.Controls.Add(bar,       0, 2);
        tbl.Controls.Add(tip,       0, 3);
        tbl.Controls.Add(_procGrid, 0, 4);
        _content.Controls.Add(tbl);
    }

    void RefreshProcGrid()
    {
        _procGrid.Rows.Clear();
        foreach (var p in _settings.WatchedProcesses)
            _procGrid.Rows.Add(p.DisplayName, p.ExeName);
    }

    void ProcFromRunning()
    {
        var list = System.Diagnostics.Process.GetProcesses()
            .Select(p => { try { return p.ProcessName + ".exe"; } catch { return ""; } })
            .Where(n => n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(n => n).ToList();
        using var d = new ProcessPickerDialog(list);
        if (d.ShowDialog(this) != DialogResult.OK || d.SelectedExe == null) return;
        ProcAdd(d.SelectedExe.Replace(".exe", "", StringComparison.OrdinalIgnoreCase), d.SelectedExe);
    }

    void ProcManually()
    {
        using var d = new ManualProcessDialog();
        if (d.ShowDialog(this) != DialogResult.OK) return;
        ProcAdd(d.DisplayName!, d.ExeName!);
    }

    void ProcAdd(string display, string exe)
    {
        if (_settings.WatchedProcesses.Any(w => w.ExeName.Equals(exe, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show($"{exe} is already in the list.", "Already added", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        _settings.WatchedProcesses.Add(new WatchedProcess { DisplayName = display, ExeName = exe });
        AccountStore.Save(_settings); RefreshProcGrid();
    }

    void ProcRemove()
    {
        if (_procGrid.SelectedRows.Count == 0) { Hint("Select a process first."); return; }
        var i = _procGrid.SelectedRows[0].Index;
        if (i < 0 || i >= _settings.WatchedProcesses.Count) return;
        _settings.WatchedProcesses.RemoveAt(i);
        AccountStore.Save(_settings); RefreshProcGrid();
    }

    // ─────────────────────────────────────────────────────────────────────────
    // TAB 2 – Notifications
    // ─────────────────────────────────────────────────────────────────────────

    void TabNotifs()
    {
        var title = MkLabel("Notifications", new Font("Segoe UI Semibold", 14f), C_TextPrimary);
        var sub   = MkLabel("Choose when Git Watcher shows your identity.", null, C_TextMuted);

        // Toggles (auto-save on change)
        _chkLaunch = MkToggle("Notify when a watched app launches",    _settings.NotifyOnLaunch);
        _chkFocus  = MkToggle("Notify when a watched app gets focus",  _settings.NotifyOnFocus);
        _chkLaunch.CheckedChanged += (_, __) => AutoSave();
        _chkFocus.CheckedChanged  += (_, __) => AutoSave();

        // Cooldown row
        var cdPanel = new Panel { BackColor = C_Surface, Dock = DockStyle.Fill };
        cdPanel.Paint += (_, e) =>
        {
            using var pen = new Pen(C_Border, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, cdPanel.Width - 1, cdPanel.Height - 1);
        };
        cdPanel.Controls.Add(new Label
        {
            Text = "Focus cooldown", ForeColor = C_TextPrimary,
            Font = new Font("Segoe UI", 9.5f),
            AutoSize = true, Top = 11, Left = 16
        });
        cdPanel.Controls.Add(new Label
        {
            Text = "seconds between repeat focus notifications",
            ForeColor = C_TextMuted, Font = new Font("Segoe UI", 8.5f),
            AutoSize = true, Top = 30, Left = 16
        });
        _nudCooldown = new NumericUpDown
        {
            Minimum = 5, Maximum = 300, Value = Math.Clamp(_settings.FocusCooldownSeconds, 5, 300),
            Width = 72, Top = 14, Left = 0,
            BackColor = C_Base, ForeColor = C_TextPrimary,
            BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        _nudCooldown.ValueChanged += (_, __) => AutoSave();
        // Right-align the spinner
        cdPanel.SizeChanged += (_, __) => _nudCooldown.Left = cdPanel.Width - _nudCooldown.Width - 16;
        cdPanel.Controls.Add(_nudCooldown);

        // Auto-save note
        var note = MkLabel("✓  Changes save automatically", null, C_TextDim);
        note.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);

        var tbl = TabLayout(
            (SizeType.Absolute, 34),
            (SizeType.Absolute, 22),
            (SizeType.Absolute, 16),
            (SizeType.Absolute, 38),
            (SizeType.Absolute, 16),
            (SizeType.Absolute, 38),
            (SizeType.Absolute, 16),
            (SizeType.Absolute, 62),
            (SizeType.Absolute, 12),
            (SizeType.Absolute, 62),
            (SizeType.Absolute, 28),
            (SizeType.Percent,  100));
        tbl.Controls.Add(title,      0, 0);
        tbl.Controls.Add(sub,        0, 1);
        tbl.Controls.Add(new Panel { BackColor = C_Base }, 0, 2);
        tbl.Controls.Add(_chkLaunch, 0, 3);
        tbl.Controls.Add(new Panel { BackColor = C_Base }, 0, 4);
        tbl.Controls.Add(_chkFocus,  0, 5);
        tbl.Controls.Add(new Panel { BackColor = C_Base }, 0, 6);
        tbl.Controls.Add(cdPanel,    0, 7);

        // Popup duration panel
        var durPanel = new Panel { BackColor = C_Surface, Dock = DockStyle.Fill };
        durPanel.Paint += (_, e) =>
        {
            using var pen = new Pen(C_Border, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, durPanel.Width - 1, durPanel.Height - 1);
        };
        durPanel.Controls.Add(new Label
        {
            Text = "Popup duration", ForeColor = C_TextPrimary,
            Font = new Font("Segoe UI", 9.5f), AutoSize = true, Top = 11, Left = 16
        });
        durPanel.Controls.Add(new Label
        {
            Text = "seconds the balloon stays visible",
            ForeColor = C_TextMuted, Font = new Font("Segoe UI", 8.5f),
            AutoSize = true, Top = 30, Left = 16
        });
        _nudDuration = new NumericUpDown
        {
            Minimum = 1, Maximum = 30, Value = Math.Clamp(_settings.PopupDurationSeconds, 1, 30),
            Width = 72, Top = 14, Left = 0,
            BackColor = C_Base, ForeColor = C_TextPrimary,
            BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        _nudDuration.ValueChanged += (_, __) => AutoSave();
        durPanel.SizeChanged += (_, __) => _nudDuration.Left = durPanel.Width - _nudDuration.Width - 16;
        durPanel.Controls.Add(_nudDuration);

        tbl.Controls.Add(new Panel { BackColor = C_Base }, 0, 8);
        tbl.Controls.Add(durPanel, 0, 9);
        tbl.Controls.Add(note,  0, 10);
        tbl.Controls.Add(new Panel { BackColor = C_Base }, 0, 11);
        _content.Controls.Add(tbl);
    }

    void AutoSave()
    {
        if (_chkLaunch == null || _chkFocus == null || _nudCooldown == null) return;
        _settings.NotifyOnLaunch        = _chkLaunch.Checked;
        _settings.NotifyOnFocus         = _chkFocus.Checked;
        _settings.FocusCooldownSeconds  = (int)_nudCooldown.Value;
        _settings.PopupDurationSeconds  = _nudDuration != null ? (int)_nudDuration.Value : 5;
        AccountStore.Save(_settings);
        Saved = true;
    }

    // ── Widget factory ────────────────────────────────────────────────────────

    DataGridView MkGrid(params string[] col_defs)
    {
        var g = new DataGridView
        {
            Dock                       = DockStyle.Fill,
            BackgroundColor            = C_Surface,
            GridColor                  = C_Border,
            BorderStyle                = BorderStyle.None,
            RowHeadersVisible          = false,
            AllowUserToAddRows         = false,
            AllowUserToDeleteRows      = false,
            AllowUserToResizeRows      = false,
            SelectionMode              = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect                = false,
            ReadOnly                   = true,
            AutoSizeColumnsMode        = DataGridViewAutoSizeColumnsMode.Fill,
            EnableHeadersVisualStyles  = false,
            ColumnHeadersHeight        = 34,
            RowTemplate                = { Height = 38 },
            Font                       = new Font("Segoe UI", 9.5f),
            CellBorderStyle            = DataGridViewCellBorderStyle.SingleHorizontal,
            DefaultCellStyle =
            {
                BackColor          = C_Surface,
                ForeColor          = C_TextPrimary,
                SelectionBackColor = C_Overlay,
                SelectionForeColor = C_TextPrimary,
                Padding            = new Padding(10, 0, 0, 0)
            },
            ColumnHeadersDefaultCellStyle =
            {
                BackColor  = C_Raised,
                ForeColor  = C_TextMuted,
                Font       = new Font("Segoe UI", 8f, FontStyle.Bold),
                Padding    = new Padding(10, 0, 0, 0),
                SelectionBackColor = C_Raised,
                SelectionForeColor = C_TextMuted
            },
            AlternatingRowsDefaultCellStyle =
            {
                BackColor          = C_Base,
                ForeColor          = C_TextPrimary,
                SelectionBackColor = C_Overlay,
                SelectionForeColor = C_TextPrimary
            }
        };
        foreach (var def in col_defs)
        {
            var p = def.Split('/');
            g.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = p[0], FillWeight = p.Length > 1 ? int.Parse(p[1]) : 50 });
        }
        return g;
    }

    Button BtnPrimary(string text, Color accent)
    {
        var b = new Button
        {
            Text = text, ForeColor = Color.White, BackColor = accent,
            FlatStyle = FlatStyle.Flat, Height = 34, Width = 110,
            Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0),
            Font = new Font("Segoe UI Semibold", 9f)
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = C_BlueHov;
        b.MouseEnter += (_, __) => b.BackColor = C_BlueHov;
        b.MouseLeave += (_, __) => b.BackColor = accent;
        return b;
    }

    Button BtnOutline(string text, Color fore)
    {
        var b = new Button
        {
            Text = text, ForeColor = fore,
            BackColor = C_Surface, FlatStyle = FlatStyle.Flat,
            Height = 34, Width = 110, Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0),
            Font = new Font("Segoe UI", 9f)
        };
        b.FlatAppearance.BorderColor = C_Border;
        b.FlatAppearance.BorderSize  = 1;
        b.FlatAppearance.MouseOverBackColor = C_Raised;
        return b;
    }

    FlowLayoutPanel BtnRow(params Button[] btns)
    {
        var f = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false, BackColor = C_Base, Padding = new Padding(0, 7, 0, 7)
        };
        foreach (var b in btns) f.Controls.Add(b);
        return f;
    }

    Label MkLabel(string text, Font? font, Color color) => new()
    {
        Text = text, Font = font ?? new Font("Segoe UI", 9.5f),
        ForeColor = color, BackColor = C_Base,
        TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill, AutoEllipsis = true
    };

    CheckBox MkToggle(string text, bool val) => new()
    {
        Text = text, Checked = val, Dock = DockStyle.Fill,
        ForeColor = C_TextPrimary, BackColor = C_Base,
        FlatStyle = FlatStyle.Flat,
        Font = new Font("Segoe UI", 10f), Cursor = Cursors.Hand
    };

    void Hint(string msg = "Please select an item first.") =>
        MessageBox.Show(msg, "Git Account Checker", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
