using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Chipher.Resources;
using Chipher.Views;

namespace Chipher;

/// <summary>
///     Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        StateChanged += (_, _) =>
        {
            FrameBorder.CornerRadius = WindowState == WindowState.Maximized
                ? new CornerRadius(0)
                : new CornerRadius(6);
        };
        NavigateTo(Page.AllPasswords);
        
        Loaded += (_, _) => SidebarIndicator.MoveTo(AllPasswordsButton, animate: false);
        UpdateAppMetadata();
    }
    
    
    
    #region WindowCorners
    
    private const int  WM_GETMINMAXINFO      = 0x0024;
    private const uint MONITOR_DEFAULTTONEAREST = 0x00000002;
    
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        HwndSource.FromHwnd(hwnd)?.AddHook(WndProc);
    }
    
    // Окно Chipher залазит под панель задач, Maximize этого не учитывал из-за WindowStyle=None
    // Запрашиваем размер рабочей области (без панели задач) и разворачиваем на правильный размер окно
    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg != WM_GETMINMAXINFO) return IntPtr.Zero;

        var mmi = Marshal.PtrToStructure<MINMAXINFO>(lParam);

        IntPtr monitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
        var info = new MONITORINFO { cbSize = Marshal.SizeOf<MONITORINFO>() };
        if (GetMonitorInfo(monitor, ref info))
        {
            RECT work = info.rcWork;   // рабочая область (без таскбара), физ. пиксели

            mmi.ptMaxPosition.X = work.Left;
            mmi.ptMaxPosition.Y = work.Top;
            mmi.ptMaxSize.X     = work.Right  - work.Left;
            mmi.ptMaxSize.Y     = work.Bottom - work.Top;
            mmi.ptMaxTrackSize.X = work.Right  - work.Left;
            mmi.ptMaxTrackSize.Y = work.Bottom - work.Top;

            Marshal.StructureToPtr(mmi, lParam, true);
            handled = true;   // не даём WindowChromeWorker перезаписать
        }

        return IntPtr.Zero;
    }
    
    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT { public int X; public int Y; }

    [StructLayout(LayoutKind.Sequential)]
    private struct MINMAXINFO
    {
        public POINT ptReserved;
        public POINT ptMaxSize;
        public POINT ptMaxPosition;
        public POINT ptMinTrackSize;
        public POINT ptMaxTrackSize;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public int cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public int dwFlags;
    }
    #endregion
    #region PageNavigation
    private enum Page { AllPasswords, Favorites, Folders, Settings, None }
    private Page _currentPage =  Page.None;
    
    private PasswordsStorageView? _passwordsView;
    private SettingsView? _settingsView;
    
    private void NavigateTo(Page page)
    {
        if (_currentPage == page) return;
        _currentPage = page;

        PageHost.Content = page switch
        {
            Page.AllPasswords => _passwordsView ??= new PasswordsStorageView(),
            Page.Settings => _settingsView ??= new SettingsView(),
            _ => null
        };
        
        var button = page switch
        {
            Page.AllPasswords => AllPasswordsButton,
            Page.Favorites    => FavoritesButton,
            Page.Folders      => FoldersButton,
            Page.Settings     => SettingsButton,
            _ => null
        };

        if (button is null) return;
            
        UpdateActiveButton(page);
        if(IsLoaded) SidebarIndicator.MoveTo(button, animate: true);
    }
    
    private void UpdateActiveButton(Page page)
    {
        AllPasswordsButton.IsChecked = page == Page.AllPasswords;
        FavoritesButton.IsChecked   = page == Page.Favorites;
        FoldersButton.IsChecked     = page == Page.Folders;
        SettingsButton.IsChecked    = page == Page.Settings;
    }

    private void AllPasswordsButton_OnClick(object sender, RoutedEventArgs e) => NavigateTo(Page.AllPasswords);
    
    private void SettingsButton_OnClick(object sender, RoutedEventArgs e) => NavigateTo(Page.Settings);
    #endregion
    #region PageMetadata
    private void UpdateAppMetadata()
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        
        var uri = new Uri("pack://application:,,,/Chipher;component/Resources/appinfo.json");
        var info = Application.GetResourceStream(uri)
                   ?? throw new FileNotFoundException("Ресурс appinfo.json не найден.");

        using var stream = info.Stream;
        var meta = JsonSerializer.Deserialize<AppMetadata>(stream, options)
                   ?? throw new InvalidOperationException("appinfo.json пустой или невалидный");

        VersionTextBlock.Text = "Версия: " + meta.Version;
    }
    #endregion
}
