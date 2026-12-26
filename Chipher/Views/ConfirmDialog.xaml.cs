using System.Windows;
using System.Windows.Input;

namespace Chipher.Views;

public partial class ConfirmDialog : Window
{
    public string Message    { get; }
    public string ConfirmText { get; }
    public string CancelText { get; }

    public ConfirmDialog(string title, string message,
        string confirmText = "ОК", string cancelText = "Отмена")
    {
        InitializeComponent();

        Title = title;
        Message = message;
        ConfirmText = confirmText;
        CancelText = cancelText;

        DataContext = this;
    }

    private void Header_DragMove(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

    private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        => DialogResult = true;

    private void CancelButton_Click(object sender, RoutedEventArgs e)
        => DialogResult = false;

    private void CloseButton_Click(object sender, RoutedEventArgs e)
        => DialogResult = false;
}
