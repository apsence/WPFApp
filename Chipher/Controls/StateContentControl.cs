using System.Windows;
using System.Windows.Controls;

namespace Chipher.Controls;

/// <summary>
/// Контрол с двумя произвольными визуальными состояниями.
/// Content — дефолтное, ActiveContent — активное. Переключаются по IsActive.
/// </summary>
public class StateContentControl : ContentControl
{
    public static readonly DependencyProperty ActiveContentProperty =
        DependencyProperty.Register(
            nameof(ActiveContent), typeof(object), typeof(StateContentControl),
            new PropertyMetadata(null));

    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(nameof(IsActive), typeof(bool?), typeof(StateContentControl),
            new PropertyMetadata((bool?)false));

    public object? ActiveContent
    {
        get => GetValue(ActiveContentProperty);
        set => SetValue(ActiveContentProperty, value);
    }

    public bool? IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    static StateContentControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(StateContentControl),
            new FrameworkPropertyMetadata(typeof(StateContentControl)));
    }
}
