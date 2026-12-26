using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Chipher.Controls;

public class NavTabButton : RadioButton
{
    public static readonly DependencyProperty IconContentProperty =
        DependencyProperty.Register(nameof(IconContent), typeof(object), typeof(NavTabButton),
            new PropertyMetadata(null));

    public static readonly DependencyProperty ActiveIconContentProperty =
        DependencyProperty.Register(nameof(ActiveIconContent), typeof(object), typeof(NavTabButton),
            new PropertyMetadata(null));

    public static readonly DependencyProperty TrailingIconSourceProperty =
        DependencyProperty.Register(nameof(TrailingIconSource), typeof(ImageSource), typeof(NavTabButton),
            new PropertyMetadata(null));

    public object? IconContent { get => GetValue(IconContentProperty); set => SetValue(IconContentProperty, value); }
    public object? ActiveIconContent { get => GetValue(ActiveIconContentProperty); set => SetValue(ActiveIconContentProperty, value); }
    public ImageSource? TrailingIconSource { get => (ImageSource?)GetValue(TrailingIconSourceProperty); set => SetValue(TrailingIconSourceProperty, value); }
}
