using Avalonia;
using Avalonia.Controls;

namespace OmniAI.Desktop.Views;

/// <summary>A setting: its name, its control, and a line that explains what it changes.</summary>
public class Setting : ContentControl
{
    public static readonly StyledProperty<string?> LabelProperty = AvaloniaProperty.Register<Setting, string?>(nameof(Label));

    public static readonly StyledProperty<string?> HintProperty = AvaloniaProperty.Register<Setting, string?>(nameof(Hint));

    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string? Hint
    {
        get => GetValue(HintProperty);
        set => SetValue(HintProperty, value);
    }
}
