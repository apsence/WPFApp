using System.Windows;
using System.Windows.Controls;

namespace Chipher.Views;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
        Loaded += (_, _) => SidebarIndicator.MoveTo(ApplicationTab, animate: false);
    }
    
    private void Category_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement fe || fe.Tag is not string key) return;

        if (FindName(key + "Card") is FrameworkElement card)
        {
            var y = card.TransformToAncestor(SettingsStack)
                .Transform(new Point(0, 0)).Y;
            SettingsScroll.ScrollToVerticalOffset(y);
        }

        if (sender is UIElement el)
            SidebarIndicator.MoveTo(el, animate: true);
    }

    private void ResetSettingsButton_OnClick(object sender, RoutedEventArgs e)
    {
        ConfirmDialog dialog = new ConfirmDialog(
            title: "Сбросить настройки?",
            message: $"Все настройки будут сброшены к состоянию по умолчанию. Это действие нельзя отменить.",
            confirmText: "Сбросить",
            cancelText: "Отменить")
        {
            Owner = Window.GetWindow(this)
        };
        
        if (dialog.ShowDialog() == true)
        {
            
        }
        
    }
}
