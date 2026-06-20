using GitAccountChecker.Models;

namespace GitAccountChecker.Forms;

public class AccountManagerForm : Form
{
    // ─── Colors ───────────────────────────────────────────────────────────────
    private static readonly Color BgDark      = Color.FromArgb(18, 18, 28);
    private static readonly Color BgCard      = Color.FromArgb(30, 30, 45);
    private static readonly Color BgHover     = Color.FromArgb(40, 40, 60);
    private static readonly Color AccentBlue  = Color.FromArgb(88, 130, 255);
    private static readonly Color AccentGreen = Color.FromArgb(80, 220, 140);
    private static readonly Color TextPrimary = Color.FromArgb(230, 230, 255);
    private static readonly Color TextMuted   = Color.FromArgb(140, 140, 175);
    private static readonly Color BorderColor = Color.FromArgb(55, 55, 80);

    private AppSettings _settings;
    private DataGridView _grid = null!;
    private Label _currentLabel = null!;

    public AccountManagerForm(AppSettings settings)
    {
        _settings = settings;
        InitializeLayout();
        RefreshGrid();
        RefreshCurrentLabel();
    }

    private void InitializeLayout()
    {
        Text = "Git Account Checker — Accounts";
        Size = new Size(680, 520);
        MinimumSize = new Size(560, 420);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = BgDark;
        ForeColor = TextPrimary;
        Font = new Font("Segoe UI", 9.5f);
        FormBorderStyle = FormBorderStyle.Sizable;

        // ── Header ───────────────────────────────────────────────────────────
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = BgCard,
            Padding = new Padding(18, 0, 18, 0)
        };
        Controls.Add(header);

        var title = new Label
        {
            Text = "🔑  Git Accounts",
            Font = new Font("Segoe UI Semibold", 16f),
            ForeColor = TextPrimary,
            AutoSize = true,
            Top = 16,
            Left = 18
        };
        header.Controls.Add(title);

        // ── Current identity banner ───────────────────────────────────────────
        var bannerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = Color.FromArgb(28, 45, 65),
            Padding = new Padding(18, 0, 18, 0)
        };
        Controls.Add(bannerPanel);

        var bannerLbl = new Label
        {
            Text = "ACTIVE IDENTITY",
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            ForeColor = AccentBlue,
            AutoSize = true,
            Top = 6, Left = 18
        };
        bannerPanel.Controls.Add(bannerLbl);

        _currentLabel = new Label
        {
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = AccentGreen,
            AutoSize = true,
            Top = 24, Left = 18
        };
        bannerPanel.Controls.Add(_currentLabel);

        // ── Grid ─────────────────────────────────────────────────────────────
        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = BgDark,
            GridColor = BorderColor,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersHeight = 36,
            RowTemplate = { Height = 38 },
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = TextPrimary,
            DefaultCellStyle =
            {
                BackColor = BgCard,
                ForeColor = TextPrimary,
                SelectionBackColor = BgHover,
                SelectionForeColor = TextPrimary,
                Padding = new Padding(6, 0, 0, 0)
            },
            ColumnHeadersDefaultCellStyle =
            {
                BackColor = BgCard,
                ForeColor = TextMuted,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Padding = new Padding(6, 0, 0, 0)
            },
            AlternatingRowsDefaultCellStyle =
            {
                BackColor = Color.FromArgb(24, 24, 38),
                ForeColor = TextPrimary,
                SelectionBackColor = BgHover,
                SelectionForeColor = TextPrimary,
            }
        };
        _grid.EnableHeadersVisualStyles = false;
        _grid.CellDoubleClick += (_, __) => EditSelected();

        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Label",  HeaderText = "Label",       FillWeight = 30 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name",   HeaderText = "Name",        FillWeight = 35 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email",  HeaderText = "Email",       FillWeight = 35 });
        Controls.Add(_grid);

        // ── Bottom button bar ───────────────────────────────────────────────
        var bar = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 58,
            BackColor = BgCard,
            Padding = new Padding(12, 10, 12, 10)
        };
        Controls.Add(bar);

        var btnSwitch = MakeButton("⚡ Switch", AccentGreen, BgCard);
        var btnAdd    = MakeButton("＋ Add",    AccentBlue,  BgCard);
        var btnEdit   = MakeButton("✏ Edit",   AccentBlue,  BgCard);
        var btnDelete = MakeButton("🗑 Delete", Color.FromArgb(220, 80, 80), BgCard);

        btnSwitch.Click += (_, __) => SwitchSelected();
        btnAdd.Click    += (_, __) => AddAccount();
        btnEdit.Click   += (_, __) => EditSelected();
        btnDelete.Click += (_, __) => DeleteSelected();

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = BgCard
        };
        flow.Controls.AddRange(new Control[] { btnDelete, btnEdit, btnAdd, btnSwitch });
        bar.Controls.Add(flow);
    }

    private static Button MakeButton(string text, Color fore, Color back)
    {
        var btn = new Button
        {
            Text = text,
            ForeColor = fore,
            BackColor = Color.FromArgb(40, 40, 58),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Width = 110,
            Height = 36,
            Cursor = Cursors.Hand,
            Margin = new Padding(6, 0, 0, 0)
        };
        btn.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 80);
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 50, 72);
        return btn;
    }

    // ─── Data ─────────────────────────────────────────────────────────────────

    private void RefreshGrid()
    {
        _grid.Rows.Clear();
        foreach (var acc in _settings.Accounts)
            _grid.Rows.Add(acc.Label, acc.Name, acc.Email);
    }

    private void RefreshCurrentLabel()
    {
        var cur = GitHelper.GetCurrentUser();
        _currentLabel.Text = cur != null
            ? $"{cur.Name}  •  {cur.Email}"
            : "(not configured)";
    }

    private GitAccount? GetSelected()
    {
        if (_grid.SelectedRows.Count == 0) return null;
        var idx = _grid.SelectedRows[0].Index;
        // Always use the current in-memory list (refreshed after every operation)
        return idx >= 0 && idx < _settings.Accounts.Count ? _settings.Accounts[idx] : null;
    }

    /// <summary>Reloads settings from disk and refreshes the grid.</summary>
    private void Reload()
    {
        _settings = AccountStore.Load();
        RefreshGrid();
    }

    // ─── Actions ──────────────────────────────────────────────────────────────

    private void SwitchSelected()
    {
        var acc = GetSelected();
        if (acc == null) { ShowHint(); return; }

        if (GitHelper.SetUser(acc))
        {
            ToastService.ShowAccountSwitched(acc);
            RefreshCurrentLabel();
            MessageBox.Show($"Switched to:\n{acc.Name} <{acc.Email}>",
                "Git Account Checker", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show("Failed to apply git config. Is git installed in PATH?",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddAccount()
    {
        using var dlg = new AccountEditDialog(null);
        if (dlg.ShowDialog(this) != DialogResult.OK || dlg.Result == null) return;

        // Always load fresh from disk so we never overwrite existing accounts
        var fresh = AccountStore.Load();
        fresh.Accounts.Add(dlg.Result);
        AccountStore.Save(fresh);
        _settings = fresh;   // Update local reference
        RefreshGrid();
    }

    private void EditSelected()
    {
        var acc = GetSelected();
        if (acc == null) { ShowHint(); return; }

        using var dlg = new AccountEditDialog(acc);
        if (dlg.ShowDialog(this) != DialogResult.OK || dlg.Result == null) return;

        var fresh = AccountStore.Load();
        var idx = fresh.Accounts.FindIndex(a => a.Id == acc.Id);
        if (idx >= 0) fresh.Accounts[idx] = dlg.Result;
        else fresh.Accounts.Add(dlg.Result);
        AccountStore.Save(fresh);
        _settings = fresh;
        RefreshGrid();
    }

    private void DeleteSelected()
    {
        var acc = GetSelected();
        if (acc == null) { ShowHint(); return; }

        var r = MessageBox.Show($"Delete account \"{acc.Label}\"?", "Confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (r != DialogResult.Yes) return;

        var fresh = AccountStore.Load();
        fresh.Accounts.RemoveAll(a => a.Id == acc.Id);
        AccountStore.Save(fresh);
        _settings = fresh;
        RefreshGrid();
    }

    private void ShowHint() =>
        MessageBox.Show("Please select an account first.", "Git Account Checker",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
}

// ─── Inline edit dialog ────────────────────────────────────────────────────────

public class AccountEditDialog : Form
{
    public GitAccount? Result { get; private set; }

    private static readonly Color BgDark     = Color.FromArgb(18, 18, 28);
    private static readonly Color BgCard     = Color.FromArgb(30, 30, 45);
    private static readonly Color AccentBlue = Color.FromArgb(88, 130, 255);
    private static readonly Color TextPrimary = Color.FromArgb(230, 230, 255);
    private static readonly Color InputBg    = Color.FromArgb(24, 24, 40);

    private TextBox _tbLabel = null!, _tbName = null!, _tbEmail = null!;
    private readonly GitAccount? _existing;

    public AccountEditDialog(GitAccount? existing)
    {
        _existing = existing;
        Text = existing == null ? "Add Account" : "Edit Account";
        BuildUI();
    }

    private void BuildUI()
    {
        Size = new Size(400, 300);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = BgDark; ForeColor = TextPrimary;
        Font = new Font("Segoe UI", 9.5f);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(20),
            BackColor = BgDark
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        _tbLabel = AddField(layout, "Label",  _existing?.Label ?? "");
        _tbName  = AddField(layout, "Name",   _existing?.Name  ?? "");
        _tbEmail = AddField(layout, "Email",  _existing?.Email ?? "");

        // Buttons
        var bar = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            Dock = DockStyle.Bottom,
            Height = 50,
            BackColor = BgCard,
            Padding = new Padding(10, 7, 10, 7)
        };
        Controls.Add(bar);

        var btnOk = new Button
        {
            Text = "Save", DialogResult = DialogResult.OK,
            BackColor = AccentBlue, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Width = 80, Height = 34,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold), Cursor = Cursors.Hand
        };
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.Click += OnSave;
        bar.Controls.Add(btnOk);
        AcceptButton = btnOk;

        var btnCancel = new Button
        {
            Text = "Cancel", DialogResult = DialogResult.Cancel,
            BackColor = Color.FromArgb(45, 45, 65), ForeColor = TextPrimary,
            FlatStyle = FlatStyle.Flat, Width = 80, Height = 34,
            Cursor = Cursors.Hand
        };
        btnCancel.FlatAppearance.BorderSize = 0;
        bar.Controls.Add(btnCancel);
        CancelButton = btnCancel;
    }

    private TextBox AddField(TableLayoutPanel layout, string label, string value)
    {
        layout.Controls.Add(new Label
        {
            Text = label, AutoSize = true, Anchor = AnchorStyles.Right,
            ForeColor = Color.FromArgb(140, 140, 175)
        });

        string placeholder = "";
        if (label.Equals("Label", StringComparison.OrdinalIgnoreCase)) placeholder = "e.g. Work or Personal";
        else if (label.Equals("Name", StringComparison.OrdinalIgnoreCase)) placeholder = "e.g. Jane Doe";
        else if (label.Equals("Email", StringComparison.OrdinalIgnoreCase)) placeholder = "e.g. jane@example.com";

        var tb = new TextBox
        {
            Text = value, Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(24, 24, 40),
            ForeColor = Color.FromArgb(230, 230, 255),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 9.5f),
            AccessibleName = label,
            PlaceholderText = placeholder
        };
        layout.Controls.Add(tb);
        return tb;
    }

    private void OnSave(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_tbName.Text) || string.IsNullOrWhiteSpace(_tbEmail.Text))
        {
            MessageBox.Show("Name and Email are required.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            return;
        }
        Result = new GitAccount
        {
            Id    = _existing?.Id ?? Guid.NewGuid(),
            Label = string.IsNullOrWhiteSpace(_tbLabel.Text) ? _tbEmail.Text : _tbLabel.Text,
            Name  = _tbName.Text.Trim(),
            Email = _tbEmail.Text.Trim()
        };
    }
}
