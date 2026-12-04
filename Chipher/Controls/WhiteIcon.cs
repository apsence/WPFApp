using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Chipher.Controls;

public partial class WhiteIcon : UserControl
{
    public static readonly DependencyProperty SourceProperty =
        DependencyProperty.Register(
            nameof(Source),
            typeof(ImageSource),
            typeof(WhiteIcon),
            new PropertyMetadata(null, OnSourceChanged));

    public ImageSource? Source
    {
        get => (ImageSource?)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public WhiteIcon()
    {
        InitializeComponent();
    }

    private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not WhiteIcon icon) return;

        // Защита: MaskBrush ещё null, если Source задан в XAML ДО InitializeComponent
        if (icon.MaskBrush is null) return;

        icon.MaskBrush.ImageSource = (ImageSource?)e.NewValue;
    }
}