using System.Windows.Input;
using Chipher.Commands;

namespace Chipher.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private readonly DecryptViewModel _decrypt = new();

    private readonly EncryptViewModel _encrypt = new();
    private readonly SettingsViewModel _settings = new();

    private PageViewModel _currentPage;

    public MainViewModel()
    {
        // ShowEncryptCommand = new RelayCommand(() => CurrentPage = _encrypt);
        // ShowDecryptCommand = new RelayCommand(() => CurrentPage = _decrypt);
        // ShowSettingsCommand = new RelayCommand(() => CurrentPage = _settings);
        // CurrentPage = _encrypt;
    }

    public PageViewModel CurrentPage
    {
        get => _currentPage;
        set => SetProperty(ref _currentPage, value);
    }

    public ICommand ShowEncryptCommand { get; }
    public ICommand ShowDecryptCommand { get; }
    public ICommand ShowSettingsCommand { get; }
}