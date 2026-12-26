namespace Chipher.Logging;

public class Logs
{
    private static readonly Dictionary<string, FileLogger> Loggers = new();
    private static readonly object LoggerLock = new();

    public static FileLogger For(string name)
    {
        lock (LoggerLock)
        {
            if (!Loggers.TryGetValue(name, out var logger))
            {
                Loggers[name] = logger = new  FileLogger(name);
            }
            return logger;
        }
    }
}
