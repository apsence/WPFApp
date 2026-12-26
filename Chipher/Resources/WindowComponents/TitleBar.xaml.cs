using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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

            if (ParentWindow is EditPasswordView)
            {
                MaximizeWindowButton.IsEnabled = false;
                Title.Visibility = Visibility.Collapsed;
            }
            
        };
    }

    /// <summary>Окно, в котором лежит этот TitleBar. null — если ещё не в дереве.</summary>
    private Window? ParentWindow => Window.GetWindow(this);

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (ParentWindow is not { } window) return;

        if (e.ClickCount == 2)
        {
            if (ParentWindow is EditPasswordView || ParentWindow is LoginView) return;
            
            window.WindowState = window.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;

            e.Handled = true;
            return;
        }

        if (e.ClickCount == 1)
        {
            if(window.WindowState == WindowState.Maximized) return;
            
            window.DragMove();
        }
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
