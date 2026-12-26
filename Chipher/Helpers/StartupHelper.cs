using Microsoft.Win32;
using System.Reflection;
using System.Text;

namespace Chipher.Helpers;

public static class StartupHelper
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "Chipher";

    public static void EnableAutoStart()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
        if (key is null) return;

        // Environment.ProcessPath — надёжнее, чем Assembly.Location для single-file / publish
        var exePath = Environment.ProcessPath 
                      ?? Assembly.GetExecutingAssembly().Location;

        var value = new StringBuilder();
        value.Append('"').Append(exePath).Append('"');

        key.SetValue(AppName, value.ToString());
    }

    public static void DisableAutoStart()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
        key?.DeleteValue(AppName, throwOnMissingValue: false);
    }

    public static bool IsAutoStartEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
        return key?.GetValue(AppName) is string;
    }
}
