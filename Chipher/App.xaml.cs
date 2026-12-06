using System.Windows;
using Chipher.Services.Database;
using Chipher.Views;

namespace Chipher;

/// <summary>
///     Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DatabaseService.Initialize();

        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        LoginView login = new();
        var result = login.ShowDialog();

        if (result == true)
        {
            MainWindow mainWindow = new(); // Создаем новый экземпляр главного окна
            MainWindow = mainWindow; // Указываем wpf, какое окно теперь главное
            ShutdownMode = ShutdownMode.OnMainWindowClose;
            mainWindow.Show();
        }
        else
        {
            Shutdown();
        }
    }
}