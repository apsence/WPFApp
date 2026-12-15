using System.Windows;
using System.Windows.Controls;

namespace Chipher.Services.UI;

public static class StackPanelSpacing
{
    public static readonly DependencyProperty SpacingProperty =
        DependencyProperty.RegisterAttached(
            "Spacing",
            typeof(double),
            typeof(StackPanelSpacing),
            new PropertyMetadata(0.0, OnSpacingChanged));

    public static double GetSpacing(DependencyObject obj)
    {
        return (double)obj.GetValue(SpacingProperty);
    }

    public static void SetSpacing(DependencyObject obj, double value)
    {
        obj.SetValue(SpacingProperty, value);
    }

    private static void OnSpacingChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
    {
        if (obj is not StackPanel stackPanel) return;
        stackPanel.Loaded -= OnLoaded;
        stackPanel.Loaded += OnLoaded;
        ApplySpacing(stackPanel, (double)args.NewValue);
    }

    private static void OnLoaded(object sender, RoutedEventArgs e)
    {
        ApplySpacing((StackPanel)sender, GetSpacing((StackPanel)sender));
    }

    public static void ApplySpacing(StackPanel stackPanel, double spacing)
    {
        for (var i = 0; i < stackPanel.Children.Count; i++)
        {
            var child = (FrameworkElement)stackPanel.Children[i];
            var isLast = i == stackPanel.Children.Count - 1;

            if (stackPanel.Orientation == Orientation.Horizontal)
                child.Margin = new Thickness(0, 0, isLast ? 0 : spacing, 0);
            else
                child.Margin = new Thickness(0, 0, 0, isLast ? 0 : spacing);
        }
    }
}