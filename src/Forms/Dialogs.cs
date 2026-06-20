using GitAccountChecker.Models;

namespace GitAccountChecker.Forms;

// ─── Account Add/Edit Dialog ───────────────────────────────────────────────────

public class AccountDialog : Form
{
    public GitAccount? Result { get; private set; }
    readonly GitAccount? _existing;
    TextBox _tbLabel = null!, _tbName = null!, _tbEmail = null!;

    readonly Color Bg    = Color.FromArgb(18, 18, 28);
    readonly Color Card  = Color.FromArgb(28, 28, 44);
    readonly Color Blue  = Color.FromArgb(88, 130, 255);
    readonly Color FgText  = Color.FromArgb(220, 220, 245);
    readonly Color Muted = Color.FromArgb(120, 120, 160);
    readonly Color Input = Color.FromArgb(14, 14, 24);

    public AccountDialog(GitAccount? existing)
    {
        _existing = existing;
        Text = existing == null ? "Add Account" : "Edit Account";
        Size = new Size(420, 285);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Bg; ForeColor = FgText;
        Font = new Font("Segoe UI", 9.5f);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2,
            Padding = new Padding(22, 18, 22, 0), BackColor = Bg
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        _tbLabel = AddRow(layout, "Label",  existing?.Label ?? "");
        _tbName  = AddRow(layout, "Name",   existing?.Name  ?? "");
        _tbEmail = AddRow(layout, "Email",  existing?.Email ?? "");

        var bar = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Card, Padding = new Padding(16, 10, 16, 10) };
        Controls.Add(bar);

        var btnOk = new Button
        {
            Text = "Save", DialogResult = DialogResult.OK,
            BackColor = Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Width = 88, Height = 34, Cursor = Cursors.Hand,
            Font = new Font("Segoe UI Semibold", 9f)
        };
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.Click += (_, __) =>
        {
            if (string.IsNullOrWhiteSpace(_tbName.Text) || string.IsNullOrWhiteSpace(_tbEmail.Text))
            {
                MessageBox.Show("Name and Email are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        };

        var btnCancel = new Button
        {
            Text = "Cancel", DialogResult = DialogResult.Cancel,
            BackColor = Color.FromArgb(40, 40, 60), ForeColor = FgText,
            FlatStyle = FlatStyle.Flat, Width = 88, Height = 34, Cursor = Cursors.Hand
        };
        btnCancel.FlatAppearance.BorderSize = 0;

        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, BackColor = Card };
        flow.Controls.Add(btnCancel);
        flow.Controls.Add(btnOk);
        bar.Controls.Add(flow);

        AcceptButton = btnOk;
        CancelButton = btnCancel;
    }

    TextBox AddRow(TableLayoutPanel t, string lbl, string val)
    {
        t.Controls.Add(new Label { Text = lbl, ForeColor = Muted, AutoSize = true, Anchor = AnchorStyles.Right });

        string placeholder = "";
        if (lbl.Equals("Label", StringComparison.OrdinalIgnoreCase)) placeholder = "e.g. Work or Personal";
        else if (lbl.Equals("Name", StringComparison.OrdinalIgnoreCase)) placeholder = "e.g. Jane Doe";
        else if (lbl.Equals("Email", StringComparison.OrdinalIgnoreCase)) placeholder = "e.g. jane@example.com";

        var tb = new TextBox
        {
            Text = val, Dock = DockStyle.Fill,
            BackColor = Input, ForeColor = FgText, BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 9.5f), Margin = new Padding(0, 4, 0, 4),
            AccessibleName = lbl,
            PlaceholderText = placeholder
        };
        t.Controls.Add(tb);
        return tb;
    }
}

// ─── Process Picker Dialog ──────────────────────────────────────────────────────

public class ProcessPickerDialog : Form
{
    public string? SelectedExe { get; private set; }

    readonly Color Bg   = Color.FromArgb(18, 18, 28);
    readonly Color Card = Color.FromArgb(28, 28, 44);
    readonly Color Blue = Color.FromArgb(88, 130, 255);
    readonly Color FgText = Color.FromArgb(220, 220, 245);
    readonly Color Muted= Color.FromArgb(120, 120, 160);

    public ProcessPickerDialog(List<string> exeNames)
    {
        Text = "Add from Running Processes";
        Size = new Size(400, 460);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Bg; ForeColor = FgText;
        Font = new Font("Segoe UI", 9.5f);

        var lbl = new Label
        {
            Text = "Select a running process to watch:",
            ForeColor = Muted, Dock = DockStyle.Top, Height = 30,
            Padding = new Padding(12, 8, 0, 0)
        };

        var search = new TextBox
        {
            Dock = DockStyle.Top, Height = 30,
            BackColor = Color.FromArgb(14, 14, 24), ForeColor = FgText,
            BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9.5f),
            Margin = new Padding(12, 0, 12, 0),
            AccessibleName = "Search running processes",
            PlaceholderText = "Search..."
        };

        var list = new ListBox
        {
            Dock = DockStyle.Fill,
            BackColor = Card, ForeColor = FgText,
            BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 10f),
            SelectionMode = SelectionMode.One
        };
        list.Items.AddRange(exeNames.Cast<object>().ToArray());
        list.DoubleClick += (_, __) => Pick(list);

        search.TextChanged += (_, __) =>
        {
            list.Items.Clear();
            var q = search.Text.Trim().ToLower();
            foreach (var n in exeNames.Where(x => x.ToLower().Contains(q)))
                list.Items.Add(n);
        };

        var bar = new Panel { Dock = DockStyle.Bottom, Height = 52, BackColor = Card, Padding = new Padding(12, 8, 12, 8) };
        var btnOk = new Button
        {
            Text = "Add", BackColor = Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            DialogResult = DialogResult.OK, Width = 88, Height = 34, Cursor = Cursors.Hand,
            Font = new Font("Segoe UI Semibold", 9f)
        };
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.Click += (_, __) => Pick(list);

        var btnCancel = new Button
        {
            Text = "Cancel", BackColor = Color.FromArgb(40, 40, 60), ForeColor = FgText,
            FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel, Width = 88, Height = 34
        };
        btnCancel.FlatAppearance.BorderSize = 0;

        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, BackColor = Card };
        flow.Controls.Add(btnCancel); flow.Controls.Add(btnOk);
        bar.Controls.Add(flow);

        Controls.Add(list);
        Controls.Add(search);
        Controls.Add(lbl);
        Controls.Add(bar);
        AcceptButton = btnOk;
        CancelButton = btnCancel;
    }

    void Pick(ListBox list)
    {
        if (list.SelectedItem == null) return;
        SelectedExe = list.SelectedItem.ToString();
        DialogResult = DialogResult.OK;
        Close();
    }
}

// ─── Manual Process Dialog ──────────────────────────────────────────────────────

public class ManualProcessDialog : Form
{
    public string? DisplayName { get; private set; }
    public string? ExeName     { get; private set; }

    readonly Color Bg   = Color.FromArgb(18, 18, 28);
    readonly Color Card = Color.FromArgb(28, 28, 44);
    readonly Color Blue = Color.FromArgb(88, 130, 255);
    readonly Color FgText = Color.FromArgb(220, 220, 245);
    readonly Color Muted= Color.FromArgb(120, 120, 160);

    TextBox _tbDisplay = null!, _tbExe = null!;

    public ManualProcessDialog()
    {
        Text = "Add Process Manually";
        Size = new Size(400, 220);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Bg; ForeColor = FgText;
        Font = new Font("Segoe UI", 9.5f);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2,
            Padding = new Padding(20, 16, 20, 0), BackColor = Bg
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        layout.Controls.Add(new Label { Text = "Display Name", ForeColor = Muted, AutoSize = true, Anchor = AnchorStyles.Right });
        _tbDisplay = new TextBox { Dock = DockStyle.Fill, BackColor = Color.FromArgb(14,14,24), ForeColor = FgText, BorderStyle = BorderStyle.FixedSingle, AccessibleName = "Display Name", PlaceholderText = "e.g. Rider" };
        layout.Controls.Add(_tbDisplay);

        layout.Controls.Add(new Label { Text = ".exe name", ForeColor = Muted, AutoSize = true, Anchor = AnchorStyles.Right });
        _tbExe = new TextBox { Dock = DockStyle.Fill, BackColor = Color.FromArgb(14,14,24), ForeColor = FgText, BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "e.g. rider64.exe", AccessibleName = ".exe name" };
        layout.Controls.Add(_tbExe);

        var bar = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = Card };
        var btnOk = new Button
        {
            Text = "Add", BackColor = Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Width = 88, Height = 34, Cursor = Cursors.Hand, Font = new Font("Segoe UI Semibold", 9f)
        };
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.Click += (_, __) =>
        {
            if (string.IsNullOrWhiteSpace(_tbExe.Text)) { MessageBox.Show("Exe name required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var exe = _tbExe.Text.Trim();
            if (!exe.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) exe += ".exe";
            ExeName = exe;
            DisplayName = string.IsNullOrWhiteSpace(_tbDisplay.Text) ? exe.Replace(".exe", "") : _tbDisplay.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        };
        var btnCancel = new Button
        {
            Text = "Cancel", BackColor = Color.FromArgb(40, 40, 60), ForeColor = FgText,
            FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel, Width = 88, Height = 34
        };
        btnCancel.FlatAppearance.BorderSize = 0;
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, BackColor = Card, Padding = new Padding(10, 8, 10, 8) };
        flow.Controls.Add(btnCancel); flow.Controls.Add(btnOk);
        bar.Controls.Add(flow);
        Controls.Add(bar);
        AcceptButton = btnOk; CancelButton = btnCancel;
    }
}
