using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace MCPSoftMaker.Installer.ViewModels;

/// <summary>Turns the right-to-left flag of the chosen language into a flow direction for the whole window.</summary>
public sealed class Flow : IValueConverter
{
    public static readonly Flow Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
