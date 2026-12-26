using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Chipher.Controls;

public partial class SlidingIndicator : UserControl
{
    public SlidingIndicator() => InitializeComponent();

    /// <summary>Переместить индикатор к указанной кнопке (с анимацией или мгновенно).</summary>
    public void MoveTo(UIElement target, bool animate = true)
    {
        // target и этот контрол — соседи в одном контейнере, поэтому
        // TranslatePoint, а не TransformToAncestor (индикатор не является предком target).
        var point = target.TranslatePoint(new Point(0, 0), this);
        double targetY = point.Y;

        Pill.Height = target.RenderSize.Height;
        double barY = targetY + (target.RenderSize.Height - Bar.Height) / 2;

        if (!animate)
        {
            PillTransform.BeginAnimation(TranslateTransform.YProperty, null);
            BarTransform.BeginAnimation(TranslateTransform.YProperty, null);
            PillTransform.Y = targetY;
            BarTransform.Y = barY;
            return;
        }

        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        var duration = TimeSpan.FromMilliseconds(220);

        PillTransform.BeginAnimation(TranslateTransform.YProperty,
            new DoubleAnimation(targetY, duration) { EasingFunction = ease });
        BarTransform.BeginAnimation(TranslateTransform.YProperty,
            new DoubleAnimation(barY, duration) { EasingFunction = ease });
    }
}
