using System.Text;

namespace Chipher.Logging;

public sealed class FileLogger
{
    public enum LogStyle
    {
        Normal,
        Section
    }
    
    private static readonly string LogsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Chipher", "Logs");

    private readonly string _filePath;
    private readonly object _lock = new();
    
    public FileLogger(string name) => _filePath = Path.Combine(LogsFolder, $"{name}.log");
    
    public void Info(string message) => Info(message, LogStyle.Normal);
    public void Info(string message, LogStyle style) => WriteToFile("INFO", style ==  LogStyle.Section ? $"=== {message} ===" :  message);
    
    public void Debug(string message) => WriteToFile("DEBUG", message);
    public void Warn(string message) => WriteToFile("WARN", message);
    public void Error(string message, Exception? ex = null)
        => WriteToFile("ERROR", ex is null ? message : $"{message}\n{ex}");
    
    private void WriteToFile(string level, string message)
    {
        try
        {
            Directory.CreateDirectory(LogsFolder);
            string line = $"{DateTime.Now:HH:mm:ss.fff} [{level}] {message}\n";
            lock (_lock) File.AppendAllText(_filePath, line, Encoding.UTF8);
        }
        catch { /* лог не должен ронять приложение */ }
    }
}
