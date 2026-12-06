using System.Windows;
using System.Windows.Input;
using Chipher.ViewModels;

namespace Chipher;

/// <summary>
///     Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new MainViewModel();
        DataContext = _vm;
        _vm.CurrentPage = new SettingsViewModel();
    }
    
    
}