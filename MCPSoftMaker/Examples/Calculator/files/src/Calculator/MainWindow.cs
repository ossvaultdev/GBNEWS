namespace Calculator;

public sealed class MainWindow : Form
{
    private const string Keys = "789/456*123-0.=+";
    private readonly Engine _engine = new();
    private readonly Label _display = new()
    {
        Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 24), BackColor = Color.White, Text = "0", AutoEllipsis = true
    };

    public MainWindow()
    {
        Text = AppInfo.Name;
        ClientSize = new Size(340, 460);
        MinimumSize = new Size(280, 380);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;

        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 6, Padding = new Padding(8) };
        for (var column = 0; column < 4; column++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        for (var row = 0; row < 6; row++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100 / 6f));
        grid.Controls.Add(_display, 0, 0);
        grid.SetColumnSpan(_display, 4);
        foreach (var key in Keys) grid.Controls.Add(CreateButton(key));
        var clear = CreateButton('C');
        grid.Controls.Add(clear, 0, 5);
        grid.SetColumnSpan(clear, 4);
        Controls.Add(grid);
    }

    private Button CreateButton(char key)
    {
        // The keyboard works everywhere, so the buttons never take the focus.
        var button = new Button { Text = key.ToString(), Dock = DockStyle.Fill, Font = new Font("Segoe UI", 16), TabStop = false };
        button.Click += (_, _) => Press(key);
        return button;
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        base.OnKeyPress(e);
        Press(e.KeyChar switch { ',' => '.', '\r' => '=', (char)27 or 'c' => 'C', var key => key });
        e.Handled = true;
    }

    private void Press(char key)
    {
        _engine.Press(key);
        _display.Text = _engine.Display;
    }
}
