using CommunityToolkit.Mvvm.ComponentModel;

namespace MCPSoftMaker.ViewModels;

/// <summary>One line of the properties panel. The value is saved when the user leaves the field.</summary>
public sealed class PropertyField(
    string label, string value, Action<string> apply, IReadOnlyList<string>? options = null, bool multiline = false, Func<string, string>? show = null)
    : ObservableObject
{
    private string _value = value;

    public string Label { get; } = label;
    public IReadOnlyList<string>? Options { get; } = options;
    /// <summary>The options as the list shows them, in the language of the interface.</summary>
    public IReadOnlyList<Choice<string>>? Choices { get; } = options?.Select(o => new Choice<string>(o, show?.Invoke(o) ?? o)).ToArray();
    public Choice<string>? Choice
    {
        get => Choices?.FirstOrDefault(c => c.Value == _value);
        set => Value = value?.Value;
    }
    public bool IsChoice => Options is not null;
    public bool IsLine => Options is null && !multiline;
    public bool IsText => Options is null && multiline;

    public string? Value
    {
        get => _value;
        set
        {
            // A list being rebuilt briefly has no selection: this is not a choice of the user.
            if (value is null || value == _value) return;
            _value = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Choice));
            apply(value);
        }
    }
}
