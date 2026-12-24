using System.Globalization;
using System.Windows.Controls;

namespace UnitConverter;

public partial class MainWindow : System.Windows.Window
{
    public MainWindow()
    {
        InitializeComponent();
        QuantityBox.ItemsSource = Units.All;
        QuantityBox.SelectedIndex = 0;
    }

    private void OnQuantity(object sender, SelectionChangedEventArgs e)
    {
        if (QuantityBox.SelectedItem is not Quantity quantity) return;
        FromBox.ItemsSource = ToBox.ItemsSource = quantity.Units;
        FromBox.SelectedIndex = 0;
        ToBox.SelectedIndex = 1;
    }

    private void OnChange(object sender, EventArgs e)
    {
        // The first events arrive while the window is still being built.
        if (ResultText is null || FromBox.SelectedItem is not Unit from || ToBox.SelectedItem is not Unit to) return;
        ResultText.Text = double.TryParse(ValueBox.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            ? $"{Units.Convert(value, from, to).ToString("G8", CultureInfo.InvariantCulture)} {to.Name}"
            : "Enter a number";
    }
}
