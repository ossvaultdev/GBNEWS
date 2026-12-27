namespace Calculator;

/// <summary>The window of the design: each key is at its place of DESIGN, with its color.</summary>
public sealed class MainWindow : Form
{
    private static readonly Color Ground = ColorTranslator.FromHtml("#1E2422"), Field = ColorTranslator.FromHtml("#2B322F"), Number = ColorTranslator.FromHtml("#4A5551"),
        Operation = ColorTranslator.FromHtml("#2A6F97"), Erase = ColorTranslator.FromHtml("#B4443C"), Result = ColorTranslator.FromHtml("#2E7D4F");

    // The text of a key, what it sends to Engine and its color.
    private static readonly (string Text, char Key, Color Color)[][] Pad =
    [
        [("C", 'C', Erase), ("(", '(', Operation), (")", ')', Operation), ("\u232B", '\b', Erase)],
        [("\u221A", 'r', Operation), ("x\u00B2", 's', Operation), ("x\u02B8", '^', Operation), ("\u00F7", '/', Operation)],
        [("7", '7', Number), ("8", '8', Number), ("9", '9', Number), ("\u00D7", '*', Operation)],
        [("4", '4', Number), ("5", '5', Number), ("6", '6', Number), ("\u2212", '-', Operation)],
        [("1", '1', Number), ("2", '2', Number), ("3", '3', Number), ("+", '+', Operation)],
        [("0", '0', Number), (".", '.', Number), ("=", '=', Result)]
    ];

    private readonly Engine _engine = new();
    private readonly Label _last = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = ColorTranslator.FromHtml("#A8B5B0"), Font = new Font("Segoe UI", 10.5F), Text = "=" };
    private readonly Label _display = new()
    {
        Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 20), BackColor = Field, ForeColor = Color.White, Margin = new Padding(4), AutoEllipsis = true
    };

    public MainWindow()
    {
        Text = AppInfo.Name;
        ClientSize = new Size(360, 504);
        MinimumSize = new Size(300, 420);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Ground;
        KeyPreview = true;

        // The keys follow the size of the window.
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = Pad.Length + 2, Padding = new Padding(12, 8, 12, 8) };
        for (var column = 0; column < 4; column++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        foreach (var _ in Pad) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / Pad.Length));
        grid.Controls.Add(_last, 0, 0);
        grid.Controls.Add(_display, 0, 1);
        grid.SetColumnSpan(_last, 4);
        grid.SetColumnSpan(_display, 4);
        for (var row = 0; row < Pad.Length; row++)
        {
            for (var (i, column) = (0, 0); i < Pad[row].Length; i++, column++)
            {
                var button = CreateButton(Pad[row][i]);
                grid.Controls.Add(button, column, row + 2);
                // The key 0 is as wide as two keys.
                if (Pad[row][i].Key != '0') continue;
                grid.SetColumnSpan(button, 2);
                column++;
            }
        }
        Controls.Add(grid);
    }

    private Button CreateButton((string Text, char Key, Color Color) key)
    {
        // The keyboard works everywhere, so the buttons never take the focus.
        var button = new Button
        {
            Text = key.Text, Dock = DockStyle.Fill, Font = new Font("Segoe UI Symbol", 16), TabStop = false, FlatStyle = FlatStyle.Flat, BackColor = key.Color, ForeColor = Color.White, Margin = new Padding(4),
            AccessibleName = key.Key switch { 'C' => "Clear", '\b' => "Back", 'r' => "Root", 's' => "Square", '^' => "Power", _ => key.Text }
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => Press(key.Key);
        return button;
    }

    // Enter would start the button that was clicked last: here it always gives the result.
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData is not (Keys.Enter or Keys.Escape or Keys.Space)) return base.ProcessCmdKey(ref msg, keyData);
        if (keyData == Keys.Enter) Press('=');
        else if (keyData == Keys.Escape) Press('C');
        return true;
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        base.OnKeyPress(e);
        Press(e.KeyChar switch { ',' => '.', 'c' => 'C', var key => key });
        e.Handled = true;
    }

    private void Press(char key)
    {
        _engine.Press(key);
        _display.Text = _engine.Display;
        _last.Text = _engine.Message.Length > 0 ? _engine.Message : $"{_engine.Last} =";
    }
}
