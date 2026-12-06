namespace Chipher.Models;

public class VaultItemInput
{
    public string SiteName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    
    
    public byte[]? IconBytes { get; set; }
    public bool IsFavorite { get; set; }
}