using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using Chipher.Data; 
using Chipher.Logging;

namespace Chipher.Services;

public sealed class AutofillPipeServer
{
    private static readonly FileLogger Log = Logs.For("pipe");
    
    private static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
    
    private const string PipeName = "ChipherAutofillPipe";
    private readonly VaultRepository _repo = new();

    public void Start()
    {
        var thread = new Thread(Run) { IsBackground = true, Name = "AutofillPipe" };
        thread.Start();
    }

    private void Run()
    {
        Log.Info("Pipe server started", FileLogger.LogStyle.Section);
        while (true)
        {
            try
            {
                using var server = new NamedPipeServerStream(
                    PipeName, PipeDirection.InOut, 5,
                    PipeTransmissionMode.Byte, PipeOptions.None);

                Log.Info("Waiting for connection...");
                server.WaitForConnection();
                Log.Info("Client connected");

                using var reader = new StreamReader(server, Utf8NoBom, false, 1024, leaveOpen: true);
                using var writer = new StreamWriter(server, Utf8NoBom, 1024, leaveOpen: true) { AutoFlush = true };
                
                var readTask = Task.Run(() => reader.ReadLine());
                if (!readTask.Wait(TimeSpan.FromSeconds(5)))
                {
                    Log.Error("Readline timeout — closing connection");
                    continue;
                }
                var line = readTask.Result;
                Log.Info($"Request: {line}");

                if (string.IsNullOrWhiteSpace(line))
                {
                    Log.Info("Empty request, closing");
                    continue;
                }

                var req = JsonSerializer.Deserialize<AutofillRequest>(line,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                Log.Info($"Parsed domain: {req?.Domain}");

                var response = Handle(req!);
                Log.Info($"Response: {response}");

                writer.WriteLine(response);
                Log.Info("Response sent");
            }
            catch (Exception ex)
            {
                Log.Error($"EXCEPTION: {ex}");
            }
        }
    }

    private string Handle(AutofillRequest req)
    {
        if(AuthService.CurrentUserId == 0) 
            return JsonSerializer.Serialize(new { error = "Войдите в Chipher" });

        var items = _repo.FindByHost(AuthService.CurrentUserId, req.Domain!);
        if (items.Count == 0)
            return JsonSerializer.Serialize(new { error = "Пароль для этого сайта не найден" });

        var result = items.Select(item => new
        {
            id       = item.Id,
            siteName = item.SiteName,
            login    = item.Login,
            password = CryptoService.DecryptVaultPassword(
                item.PasswordEncrypted, AuthService.CurrentEncryptionKey)
        }).ToArray();

        return JsonSerializer.Serialize(new { items = result });
    }
    
    private sealed record AutofillRequest(string? Domain);
}
