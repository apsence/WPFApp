using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Chipher.Services.UI;

public class ClippedBorder : Border
{
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdateClip();
    }

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == CornerRadiusProperty || e.Property == BorderThicknessProperty)
            UpdateClip();
    }

    private void UpdateClip()
    {
        if (ActualWidth <= 0 || ActualHeight <= 0)
        {
            Clip = null;
            return;
        }

        double r = CornerRadius.TopLeft; // один радиус на все углы
        var clip = new RectangleGeometry(new Rect(0, 0, ActualWidth, ActualHeight), r, r);
        clip.Freeze();
        Clip = clip;
    }
}