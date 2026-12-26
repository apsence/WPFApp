using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Chipher.Commands;
using Chipher.Data;
using Chipher.Models;
using Chipher.Services;

namespace Chipher.Views;

public partial class PasswordsStorageView : UserControl
{
    private readonly VaultRepository _repo = new();
    private ListCollectionView? _view;
    private DispatcherTimer? _searchTimer;
    
    public ICommand TogglePasswordCommand { get; }
    public ICommand ToggleFavoriteCommand { get; }
    public ICommand EditItemCommand { get; }
    public ICommand DeleteItemCommand { get; }
    
    public static readonly DependencyProperty SearchQueryProperty =
        DependencyProperty.Register(nameof(SearchQuery), typeof(string),
            typeof(PasswordsStorageView), new PropertyMetadata(string.Empty));

    public string SearchQuery
    {
        get => (string)GetValue(SearchQueryProperty);
        set => SetValue(SearchQueryProperty, value);
    }
    
    public PasswordsStorageView()
    {
        InitializeComponent();
        
        TogglePasswordCommand = new RelayCommand<VaultItem>(TogglePassword);
        ToggleFavoriteCommand = new RelayCommand<VaultItem>(ToggleFavorite);
        EditItemCommand       = new RelayCommand<VaultItem>(EditItem);
        DeleteItemCommand     = new RelayCommand<VaultItem>(DeleteItem);

        // DataContext = this — чтобы Binding в DataTemplate нашёл команды
        DataContext = this;

        Loaded += (_, _) => LoadPasswords();
        _searchTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        _searchTimer.Tick += (_, _) =>
        {
            _searchTimer?.Stop();
            SearchQuery = SearchBox.Text.Trim();   // DP → биндинг в HighlightTextBlock
            _view?.Refresh();                       // пересчитать фильтр
        };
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
        
        _searchTimer?.Stop();
        _searchTimer?.Start();
    }

    private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
    { 
        SearchBoxPlaceholder.Visibility = string.IsNullOrEmpty(SearchBox.Text)
        ? Visibility.Visible
        : Visibility.Collapsed;
    }
    
    private void LoadPasswords()
    {
        if (AuthService.CurrentUserId == 0)
        {
            PasswordsList.ItemsSource = Array.Empty<VaultItem>();
            return;
        }
        var items = _repo.GetByUser(AuthService.CurrentUserId);
        PasswordsList.ItemsSource = items;
        PasswordsCountTextBlock.Text = "ⓘ Всего: " + items.Count;
        
        _view = new ListCollectionView(items) { Filter = FilterPredicate };
        PasswordsList.ItemsSource = _view;
    }
    
    private bool FilterPredicate(object obj)
    {
        var q = SearchQuery;
        if (string.IsNullOrWhiteSpace(q)) return true;
        if (obj is not VaultItem item) return false;

        return Contains(item.SiteName, q)
               || Contains(item.Url, q)
               || Contains(item.Login, q);
    }

    private static bool Contains(string src, string q)
    {
        return !string.IsNullOrEmpty(src) && src.Contains(q, StringComparison.OrdinalIgnoreCase);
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
        _repo.UpdateFavorite(item.Id,  AuthService.CurrentUserId, item.IsFavorite);
    }

    // Редактирование — открываем диалог
    private void EditItem(VaultItem item)
    {
        var edit = new EditPasswordView(item) { Owner = Window.GetWindow(this) };
        if (edit.ShowDialog() == true)
            LoadPasswords();
    }

    private void DeleteItem(VaultItem item)
    {
        var dialog = new ConfirmDialog(
            title: "Удалить запись?",
            message: $"Запись «{item.SiteName}» ({item.Login}) будет удалена навсегда. Это действие нельзя отменить.",
            confirmText: "Удалить",
            cancelText: "Отменить")
        {
            Owner = Window.GetWindow(this)
        };

        if (dialog.ShowDialog() == true)
        {
            _repo.Delete(item.Id, AuthService.CurrentUserId);
            LoadPasswords();
        }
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

    private void PasswordsList_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is not ListView listBox) return;
        
        ScrollViewer scrollViewer = FindVisualChild<ScrollViewer>(listBox);
        if (scrollViewer == null) return;
        
        // e.Delta обычно равен 120. Коэффициент 0.3 сделает шаг очень маленьким.
        double scrollAmount = e.Delta * 0.3;

        scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - scrollAmount);

        // Останавливаем стандартную обработку, чтобы ListBox не прокрутился сам
        e.Handled = true;
    }
    
    private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T typed) return typed;
            var result = FindVisualChild<T>(child);
            if (result is not null) return result;
        }
        return null;
    }
}
