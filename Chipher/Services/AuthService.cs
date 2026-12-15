namespace Chipher.Services;

public static class AuthService
{
    public static int CurrentUserId { get; private set; }
    public static byte[] CurrentEncryptionKey { get; private set; } = Array.Empty<byte>();

    public static void SetSession(int userId, byte[] encryptionKey)
    {
        CurrentUserId = userId;
        CurrentEncryptionKey = encryptionKey;
    }

    public static void ClearSession()
    {
        CurrentUserId = 0;
        CurrentEncryptionKey = Array.Empty<byte>();
    }
}