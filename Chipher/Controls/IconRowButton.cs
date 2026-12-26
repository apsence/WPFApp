using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Chipher.Controls;

public class IconRowButton : Button
{
    public static readonly DependencyProperty IconSourceProperty =
        DependencyProperty.Register(
            nameof(IconSource), typeof(ImageSource), typeof(IconRowButton),
            new PropertyMetadata(null));

    public static readonly DependencyProperty TrailingIconSourceProperty =
        DependencyProperty.Register(
            nameof(TrailingIconSource), typeof(ImageSource), typeof(IconRowButton),
            new PropertyMetadata(null));

    public static readonly DependencyProperty IconContentProperty =
        DependencyProperty.Register(nameof(IconContent), typeof(object), typeof(IconRowButton),
            new PropertyMetadata(null));
    
    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(IconRowButton),
            new PropertyMetadata(false));

    public static readonly DependencyProperty ActiveIconContentProperty =
        DependencyProperty.Register(nameof(ActiveIconContent), typeof(object), typeof(IconRowButton),
            new PropertyMetadata(null));
    
    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public ImageSource? IconSource
    {
        get => (ImageSource?)GetValue(IconSourceProperty);
        set => SetValue(IconSourceProperty, value);
    }

    public ImageSource? TrailingIconSource
    {
        get => (ImageSource?)GetValue(TrailingIconSourceProperty);
        set => SetValue(TrailingIconSourceProperty, value);
    }

    public object? IconContent
    {
        get => GetValue(IconContentProperty);
        set => SetValue(IconContentProperty, value);
    }

    public object? ActiveIconContent
    {
        get => GetValue(ActiveIconContentProperty);
        set => SetValue(ActiveIconContentProperty, value);
    }
}
