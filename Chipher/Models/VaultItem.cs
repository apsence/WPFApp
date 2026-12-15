using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Chipher.Models;

public class VaultItem : INotifyPropertyChanged
{
    public int Id { get; set; }
    public int UserId { get; set; }
    
    public string SiteName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;

    public string PasswordEncrypted { get; set; } = string.Empty;
    
    public byte[]? IconBytes { get; set; }
    
    public DateTime CreatedAt {get; set;}
    public DateTime UpdatedAt { get; set; }
    
    private bool _isFavorite;
    public bool IsFavorite
    {
        get => _isFavorite;
        set { _isFavorite = value; OnPropertyChanged(); }
    }

    private bool _isPasswordVisible;
    public bool IsPasswordVisible
    {
        get => _isPasswordVisible;
        set
        {
            _isPasswordVisible = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(DisplayedPassword));
        }
    }

    /// <summary>Расшифрованный пароль (кэшируется при первом показе).</summary>
    public string DecryptedPassword { get; set; } = string.Empty;

    /// <summary>Что показывать в UI: точки или реальный пароль.</summary>
    private string DisplayedPassword()
    {
        return IsPasswordVisible && !string.IsNullOrEmpty(DecryptedPassword)
            ? DecryptedPassword
            : "••••••••••";
    }
    
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}