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

    public ImageSource? IconSource
    {
        get => (ImageSource?)GetValue(IconSourceProperty);
        set => SetValue(IconSourceProperty, value);
    }

    public static readonly DependencyProperty TrailingIconSourceProperty =
        DependencyProperty.Register(
            nameof(TrailingIconSource), typeof(ImageSource), typeof(IconRowButton),
            new PropertyMetadata(null));

    public ImageSource? TrailingIconSource
    {
        get => (ImageSource?)GetValue(TrailingIconSourceProperty);
        set => SetValue(TrailingIconSourceProperty, value);
    }
    
    public static readonly DependencyProperty IconContentProperty =
        DependencyProperty.Register(nameof(IconContent), typeof(object), typeof(IconRowButton),
            new PropertyMetadata(null));

    public object? IconContent
    {
        get => GetValue(IconContentProperty);
        set => SetValue(IconContentProperty, value);
    }
}