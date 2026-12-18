using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using Chipher.Data; 

namespace Chipher.Services;

public sealed class AutofillPipeServer
{
    private const string PipeName = "ChipherAutofillPipe";
    private readonly VaultRepository _repo = new();

    public void Start()
    {
        var thread = new Thread(Run) { IsBackground = true, Name = "AutofillPipe" };
        thread.Start();
    }

    private void Run()
    {
        while (true)
        {
            try
            {
                using var server = new NamedPipeServerStream(PipeName, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.None);
                server.WaitForConnection();
                
                using var reader = new StreamReader(server, Encoding.UTF8);
                using var writer = new StreamWriter(server, Encoding.UTF8) { AutoFlush = true };
                
                var line =  reader.ReadLine();
                if(string.IsNullOrWhiteSpace(line)) continue;

                var req = JsonSerializer.Deserialize<AutofillRequest>(line);
                writer.WriteLine(Handle(req!));
            }
            catch (Exception e)
            {
                Debug.WriteLine( "[AutofillPipe]: " + e);
            }
        }
    }

    private string Handle(AutofillRequest req)
    {
        if(AuthService.CurrentUserId == 0) 
            return JsonSerializer.Serialize(new { error = "Войдите в Chipher" });

        var items = _repo.FindByHost(AuthService.CurrentUserId, req.Domain!);
        if (items.Count == 0)
            return JsonSerializer.Serialize(new { error = "not found" });

        // Для MVP — первый (например, избранный или последний использованный)
        var item = items[0];
        var password = CryptoService.DecryptVaultPassword(
            item.PasswordEncrypted, AuthService.CurrentEncryptionKey);

        return JsonSerializer.Serialize(new { login = item.Login, password });
    }
    
    private sealed record AutofillRequest(string? Domain);
}