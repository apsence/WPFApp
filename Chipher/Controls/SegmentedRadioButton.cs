using System.Windows;
using System.Windows.Controls;

namespace Chipher.Controls;

public class SegmentedRadioButton : RadioButton
{
    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius),
            typeof(SegmentedRadioButton), new PropertyMetadata(new CornerRadius(14)));

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }
}
