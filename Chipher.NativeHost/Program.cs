using System.IO.Pipes;
using System.Text;
using System.Text.Json;

namespace Chipher.NativeHost;

internal static class Program
{
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private const string PipeName = "ChipherAutofillPipe";

    private static int Main()
    {
        try
        {
            // 1. Читаем сообщение от Chrome (stdin)
            var requestJson = ReadMessage();
            if (string.IsNullOrWhiteSpace(requestJson))
            {
                SendMessage(JsonSerializer.Serialize(new { error = "empty request" }));
                return 0;
            }

            var req = JsonSerializer.Deserialize<Request>(requestJson, JsonOptions);
            if (req?.Domain is null)
            {
                SendMessage(JsonSerializer.Serialize(new { error = "no domain" }));
                return 0;
            }

            // 2. Пробуем связаться с Chipher по Named Pipe (таймаут 2 с)
            var response = QueryChipher(req.Domain);
            SendMessage(response);
            return 0;
        }
        catch (Exception ex)
        {
            // Никаких Console.WriteLine в stdout! Только stderr + JSON-ответ.
            Console.Error.WriteLine(ex);
            SendMessage(JsonSerializer.Serialize(new { error = ex.Message }));
            return 0;
        }
    }
    
    private static string QueryChipher(string domain)
    {
        try
        {
            using var pipe = new NamedPipeClientStream(".", PipeName,
                PipeDirection.InOut, PipeOptions.None, System.Security.Principal.TokenImpersonationLevel.None);
            pipe.Connect(2000); // мс

            using var writer = new StreamWriter(pipe, Encoding.UTF8) { AutoFlush = true };
            using var reader = new StreamReader(pipe, Encoding.UTF8);

            writer.WriteLine(JsonSerializer.Serialize(new { domain }));
            var line = reader.ReadLine();

            return line ?? JsonSerializer.Serialize(new { error = "no response from Chipher" });
        }
        catch (TimeoutException)
        {
            return JsonSerializer.Serialize(new { error = "Chipher не запущен или не выполнен вход" });
        }
        catch (Exception ex)
        {
            return JsonSerializer.Serialize(new { error = $"pipe: {ex.Message}" });
        }
    }

    
    // Чтение сообщения от Chrome
    static string ReadMessage()
    {
        var stdin = Console.OpenStandardInput();
        byte[] lenBytes = new byte[4];
        stdin.Read(lenBytes, 0, 4);
        int len = BitConverter.ToInt32(lenBytes, 0);
        byte[] msgBytes = new byte[len];
        int read = 0;
        while (read < len) read += stdin.Read(msgBytes, read, len - read);
        return Encoding.UTF8.GetString(msgBytes);
    }

    // Отправка ответа
    static void SendMessage(string json)
    {
        var stdout = Console.OpenStandardOutput();
        byte[] bytes = Encoding.UTF8.GetBytes(json);
        stdout.Write(BitConverter.GetBytes(bytes.Length), 0, 4);
        stdout.Write(bytes, 0, bytes.Length);
        stdout.Flush();
    }

    private sealed record Request(string? Domain);
}
