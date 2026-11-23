using System.Windows.Input;
using Chipher.Commands;

namespace Chipher.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    
    private PageViewModel _currentPage;
    public PageViewModel CurrentPage
    {
        get => _currentPage;
        set => SetProperty(ref _currentPage, value);
    }
    
    private readonly EncryptViewModel _encrypt = new();
    private readonly DecryptViewModel _decrypt = new();
    private readonly SettingsViewModel _settings = new();

    public ICommand ShowEncryptCommand { get; }
    public ICommand ShowDecryptCommand { get; }
    public ICommand ShowSettingsCommand { get; }
    
    public MainViewModel()
    {
        ShowEncryptCommand = new RelayCommand(() => CurrentPage = _encrypt);
        ShowDecryptCommand = new RelayCommand(() => CurrentPage = _decrypt);
        ShowSettingsCommand = new RelayCommand(() => CurrentPage = _settings);
        CurrentPage = _encrypt;
    }
    
}