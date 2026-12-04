using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Chipher.Views;

namespace Chipher.Resources.WindowComponents;

public partial class TitleBar : UserControl
{
    public TitleBar()
    {
        InitializeComponent();
        
        Loaded += (_, _) =>
        {
            if (ParentWindow is LoginView)
                MaximizeWindowButton.IsEnabled = false;
            
        };
    }

    /// <summary>Окно, в котором лежит этот TitleBar. null — если ещё не в дереве.</summary>
    private Window? ParentWindow => Window.GetWindow(this);

    private void TitleBar_DragMove(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState != MouseButtonState.Pressed) return;
        if (ParentWindow is not { } window) return;

        // DragMove на maximized окне работает криво — сначала восстанавливаем.
        if (window.WindowState == WindowState.Maximized)
            window.WindowState = WindowState.Normal;

        window.DragMove();
    }

    private void MinimizeWindow(object sender, RoutedEventArgs e)
    {
        
        if (ParentWindow is { } window)
            window.WindowState = WindowState.Minimized;
    }

    private void ToggleMaximizeWindow(object sender, RoutedEventArgs e)
    {
        if (ParentWindow is not { } window) return;
        if (window is LoginView) return;

        window.WindowState = window.WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }

    private void CloseWindow(object sender, RoutedEventArgs e)
    {
        ParentWindow?.Close();
    }
}