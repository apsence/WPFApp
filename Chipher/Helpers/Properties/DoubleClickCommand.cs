
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Chipher.Helpers.Properties;

public static class DoubleClickCommand
{
    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.RegisterAttached(
            "Command",
            typeof(ICommand),
            typeof(DoubleClickCommand),
            new PropertyMetadata(null, OnCommandChanged));

    public static readonly DependencyProperty CommandParameterProperty =
        DependencyProperty.RegisterAttached(
            "CommandParameter",
            typeof(object),
            typeof(DoubleClickCommand),
            new PropertyMetadata(null));

    public static void SetCommand(DependencyObject element, ICommand value)
        => element.SetValue(CommandProperty, value);

    public static ICommand GetCommand(DependencyObject element)
        => (ICommand)element.GetValue(CommandProperty);

    public static void SetCommandParameter(DependencyObject element, object value)
        => element.SetValue(CommandParameterProperty, value);

    public static object GetCommandParameter(DependencyObject element)
        => element.GetValue(CommandParameterProperty);

    private static void OnCommandChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not UIElement element)
            return;

        if (e.OldValue is null && e.NewValue is not null)
        {
            element.PreviewMouseLeftButtonDown += OnPreviewMouseLeftButtonDown;
        }
        else if (e.OldValue is not null && e.NewValue is null)
        {
            element.PreviewMouseLeftButtonDown -= OnPreviewMouseLeftButtonDown;
        }
    }

    private static void OnPreviewMouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.ClickCount != 2 || sender is not FrameworkElement element)
            return;

        var command = GetCommand(element);

        if (command is null)
            return;

        // Если CommandParameter явно не задан,
        // передаём DataContext самого элемента.
        var parameter = element.ReadLocalValue(CommandParameterProperty)
            == DependencyProperty.UnsetValue
                ? element.DataContext
                : GetCommandParameter(element);

        if (command.CanExecute(parameter))
            command.Execute(parameter);
    }
}
