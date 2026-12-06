using System.Windows;
using System.Windows.Controls;

namespace Chipher.Views;

public partial class PasswordsStorageView : UserControl
{
    
    public PasswordsStorageView()
    {
        InitializeComponent();
    }

    private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
    {
        EditPasswordView _addPasswordView = new();
        
        _addPasswordView.Owner = Window.GetWindow(this);
        
        _addPasswordView.ShowDialog();
    }
}