namespace Template.DesktopApp.Converters;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

public sealed class TableRowItemConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is RoutedEventArgs { Source: Visual visual } ? visual.FindAncestorOfType<TableViewRow>(true)?.DataContext : null;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
