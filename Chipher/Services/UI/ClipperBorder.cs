using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Chipher.Services.UI;

public class ClippedBorder : Border
{
    
    private Window? _window;

    public ClippedBorder()
    {
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }
    
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _window = Window.GetWindow(this);
        if (_window is not null)
            _window.StateChanged += OnWindowStateChanged;
        UpdateClip();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (_window is not null)
            _window.StateChanged -= OnWindowStateChanged;
        _window = null;
    }
    
    private void OnWindowStateChanged(object? sender, EventArgs e) => UpdateClip();
    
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

        // В maximized окно прижато к краям экрана — скругления там превращаются
        // в «дырки» (alpha=0 → клик уходит в окно под нами). Делаем углы прямыми.
        bool maximized = _window?.WindowState == WindowState.Maximized;
        double r = maximized ? 0 : CornerRadius.TopLeft;

        if (r <= 0)
        {
            Clip = null;   // без клипа весь прямоугольник залит фоном → всё кликабельно
            return;
        }

        var clip = new RectangleGeometry(new Rect(0, 0, ActualWidth, ActualHeight), r, r);
        clip.Freeze();
        Clip = clip;
    }
}
