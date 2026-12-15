using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Chipher.Helpers;
using Microsoft.Win32;
using Chipher.Data;
using Chipher.Models;
using Chipher.Services;

namespace Chipher.Views;

public partial class EditPasswordView : Window
{
    private readonly VaultItemValidator _validator = new();
    private byte[]? _selectedIconBytes;
    private readonly int? _editingItemId = null;
    public EditPasswordView(VaultItem? itemToEdit = null)
    {
        InitializeComponent();
        
        if (itemToEdit != null)
        {
            // === РЕЖИМ РЕДАКТИРОВАНИЯ ===
            _editingItemId = itemToEdit.Id;
            
            SiteNameBox.Text = itemToEdit.SiteName;
            UrlBox.Text = itemToEdit.Url;
            LoginBox.Text =  itemToEdit.Login;

            // Расшифровываем пароль и ставим в инпут
            string plainPassword = CryptoService.DecryptVaultPassword(
                itemToEdit.PasswordEncrypted, AuthService.CurrentEncryptionKey);
            PasswordInput.Password = plainPassword;
            
            FavoriteCheckBox.IsChecked = itemToEdit.IsFavorite;
            
            // Восстаанвливаем иконку
            if (itemToEdit.IconBytes != null)
            {
                _selectedIconBytes = itemToEdit.IconBytes;
                IconImage.Source = ImageHelper.BytesToImage(_selectedIconBytes);
            }
            
            // Меняем текст UI
            this.Title = "Редактирование пароля";
            WindowHeader.Text = "Редактирование пароля";
            SaveButton.Content = "Сохранить изменения";
        }
        else
        {
            // === РЕЖИМ ДОБАВЛЕНИЯ ===
            this.Title = "Новый пароль";
            WindowHeader.Text = "Добавление пароля";
            SaveButton.Content = "Сохранить пароль";
        }
    }

    private void CloseWindowButton_OnClick(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void PasswordInput_LostFocus(object sender, RoutedEventArgs e)
    {
        // Здесь логика, которая должна выполняться при потере фокуса
        // Например, валидация пароля и вывод ошибки в HintTextBlock
    }


    private void EditIconButton_OnClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выберите иконку для сайта",
            Filter = "Image files (*.png;*.jpg;*.jpeg;*.ico)|*.png;*.jpg;*.jpeg;*.ico|All files (*.*)|*.*"
        };

        if (dialog.ShowDialog() == true)
        {
            // 1. Обрабатываем файл (конвертация в PNG)
            var processedBytes = ImageHelper.ProcessImageFile(dialog.FileName);

            if (processedBytes != null)
            {
                _selectedIconBytes = processedBytes;

                // 2. Обновляем картинку в UI
                var imageSource = ImageHelper.BytesToImage(_selectedIconBytes);
                if (imageSource != null) IconImage.Source = imageSource;
            }
            else
            {
                MessageBox.Show("Не удалось загрузить изображение. Возможно, файл поврежден.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void SaveButton_OnClick(object sender, RoutedEventArgs e)
    {
        // 1. Собираем данные из UI
        var input = new VaultItemInput
        {
            SiteName = SiteNameBox.Text.Trim(),
            Url = UrlBox.Text.Trim(),
            Login = LoginBox.Text.Trim(),
            Password = PasswordInput.Password, 
            IconBytes = _selectedIconBytes,
            IsFavorite = FavoriteCheckBox.IsChecked == true
        };

        //var encrypted = CryptoService.EncryptVaultPassword(input.Password, AuthService.CurrentEncryptionKey);
        
        // 2. Валидируем
        var validator = new VaultItemValidator();
        var validationResult = validator.Validate(input);

        if (!validationResult.IsValid)
        {
            var errors = string.Join(Environment.NewLine, validationResult.Errors.Select(x => x.ErrorMessage));
            MessageBox.Show(errors, "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // 3. ПРОВЕРКА СЕССИИ (Защита от сбоев)
        // Если ключа нет или ID = 0, значит пользователь как-то попал сюда без логина
        if (AuthService.CurrentUserId == 0 || AuthService.CurrentEncryptionKey.Length == 0)
        {
            MessageBox.Show("Сессия истекла. Пожалуйста, войдите в систему заново.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        // 4. ШИФРУЕМ ПАРОЛЬ И БЕРЕМ ID ПОЛЬЗОВАТЕЛЯ
        string encryptedPassword = CryptoService.EncryptVaultPassword(input.Password, AuthService.CurrentEncryptionKey);
        int currentUserId = AuthService.CurrentUserId;

        // 5. Сохраняем в БД
        try
        {
            using var connection = DatabaseService.GetConnection();
            using var command = connection.CreateCommand();

            if (_editingItemId == null)
            {
                // === ДОБАВЛЕНИЕ (INSERT) ===
                command.CommandText = """
                    INSERT INTO VaultItems (UserId, SiteName, Url, Login, PasswordEncrypted, Icon, IsFavorite, CreatedAt, UpdatedAt)
                    VALUES (@userId, @siteName, @url, @login, @pwd, @icon, @fav, @now, @now);
                    """;
                command.Parameters.AddWithValue("@now", DateTime.UtcNow.ToString("O"));
            }
            else
            {
                // === РЕДАКТИРОВАНИЕ (UPDATE) ===
                command.CommandText = """
                    UPDATE VaultItems 
                    SET SiteName = @siteName, 
                        Url = @url, 
                        Login = @login, 
                        PasswordEncrypted = @pwd, 
                        Icon = @icon, 
                        IsFavorite = @fav, 
                        UpdatedAt = @now
                    WHERE Id = @id AND UserId = @userId;
                    """;
                command.Parameters.AddWithValue("@id", _editingItemId.Value);
                command.Parameters.AddWithValue("@now", DateTime.UtcNow.ToString("O"));
            }

            // Общие параметры для обоих запросов
            command.Parameters.AddWithValue("@userId", currentUserId);
            command.Parameters.AddWithValue("@siteName", input.SiteName);
            command.Parameters.AddWithValue("@url", input.Url);
            command.Parameters.AddWithValue("@login", input.Login);
            command.Parameters.AddWithValue("@pwd", encryptedPassword);
            command.Parameters.AddWithValue("@icon", (object?)input.IconBytes ?? DBNull.Value);
            command.Parameters.AddWithValue("@fav", input.IsFavorite ? 1 : 0);

            command.ExecuteNonQuery();

            DialogResult = true; // Закрываем окно
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}