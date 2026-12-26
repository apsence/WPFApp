using System.Windows;
using Chipher.Data;
using Chipher.Services;
using Chipher.Views;

namespace Chipher;

/// <summary>
///     Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public static AutofillPipeServer PipeServer { get; } = new();
    
    public App()
    {
        // DispatcherUnhandledException += (s, e) =>
        // {
        //     MessageBox.Show(
        //         $"{e.Exception.GetType().Name}: {e.Exception.Message}\n\n{e.Exception.StackTrace}",
        //         "Unhandled exception");
        //     e.Handled = true;
        // };
        //
        // AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        // {
        //     var ex = e.ExceptionObject as Exception;
        //     MessageBox.Show(
        //         $"AppDomain: {ex?.GetType().Name}: {ex?.Message}\n\n{ex?.StackTrace}",
        //         "Unhandled (AppDomain)");
        // };
    }
    
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DatabaseService.Initialize();
        PipeServer.Start();

        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        LoginView login = new();
    
        if (login.ShowDialog() == true)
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
