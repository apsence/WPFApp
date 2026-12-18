using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Chipher.Commands;
using Chipher.Data;
using Chipher.Models;
using Chipher.Services;

namespace Chipher.Views;

public partial class PasswordsStorageView : UserControl
{
    private readonly VaultRepository _repo = new();
    
    public ICommand TogglePasswordCommand { get; }
    public ICommand ToggleFavoriteCommand { get; }
    public ICommand EditItemCommand { get; }
    
    public PasswordsStorageView()
    {
        InitializeComponent();
        
        TogglePasswordCommand = new RelayCommand<VaultItem>(TogglePassword);
        ToggleFavoriteCommand = new RelayCommand<VaultItem>(ToggleFavorite);
        EditItemCommand       = new RelayCommand<VaultItem>(EditItem);

        // DataContext = this — чтобы Binding в DataTemplate нашёл команды
        DataContext = this;

        Loaded += (_, _) => LoadPasswords();
    }

    private void SearchBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        string text = SearchBox.Text;

        if (string.IsNullOrEmpty(text))
        {
            SearchBoxPlaceholder.Visibility = Visibility.Visible;
        }
        else
        {
            SearchBoxPlaceholder.Visibility = Visibility.Collapsed;
        }
    }

    private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
    {
        
    }
    
    private void LoadPasswords()
    {
        if (AuthService.CurrentUserId == 0)
        {
            PasswordsList.ItemsSource = Array.Empty<VaultItem>();
            return;
        }
        PasswordsList.ItemsSource = _repo.GetByUser(AuthService.CurrentUserId);
        PasswordsCountTextBlock.Text = "ⓘ Всего: " + PasswordsList.Items.Count;
    }

    // Показать/скрыть пароль конкретной строки
    private void TogglePassword(VaultItem item)
    {
        // При первом показе — расшифровываем и кэшируем
        if (item.IsPasswordVisible && string.IsNullOrEmpty(item.DecryptedPassword))
        {
            item.DecryptedPassword = CryptoService.DecryptVaultPassword(
                item.PasswordEncrypted, AuthService.CurrentEncryptionKey);
        }

        item.IsPasswordVisible = !item.IsPasswordVisible;
    }

    // Избранное — переключаем и сразу пишем в БД
    private void ToggleFavorite(VaultItem item)
    {
        item.IsFavorite = !item.IsFavorite;
        _repo.UpdateFavorite(item.Id, item.IsFavorite);
    }

    // Редактирование — открываем диалог
    private void EditItem(VaultItem item)
    {
        var edit = new EditPasswordView(item) { Owner = Window.GetWindow(this) };
        if (edit.ShowDialog() == true)
            LoadPasswords();
    }

    // Добавление нового пароля
    private void AddNewPassword_Click(object sender, RoutedEventArgs e)
    {
        // DataContext тут не VaultItem — мы в шапке, а не в строке списка.
        // Для добавления просто открываем пустую форму.
        var editWindow = new EditPasswordView { Owner = Window.GetWindow(this) };
        if (editWindow.ShowDialog() == true)
            LoadPasswords();
    }
}