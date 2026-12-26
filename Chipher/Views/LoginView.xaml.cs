using System.Windows;
using System.Windows.Controls;
using Chipher.Helpers;
using ValidationResult = FluentValidation.Results.ValidationResult;
using System.Security.Cryptography;
using System.Windows.Input;
using Chipher.Data;
using Chipher.Resources;
using Chipher.Services;
using Chipher.Services.Cheats;
using Microsoft.Data.Sqlite;

namespace Chipher.Views;

public partial class LoginView
{
    public enum PagesEnum
    {
        Login,
        Register
    }

    private readonly record struct FieldValidation(
        string Label,
        Func<string> GetValue,
        Func<string, string?> Validate
    );

    private readonly EmailValidator _emailValidator = new();
    private readonly PasswordValidator _passwordValidator = new();

    private readonly FieldValidation[] _validationFields;
    private bool _confirmPasswordTouched;

    private bool _emailTouched;

    private bool _isUpdatingPassword;

    private bool _passwordTouched;

    public LoginView()
    {
        InitializeComponent();
        ApplySavedSettings();

        _validationFields = new[]
        {
            new FieldValidation("Email", () => EmailBox.Text, v => FirstError(_emailValidator.Validate(v))),

            new FieldValidation("Пароль", () => PasswordInput.Password,
                v => FirstError(_passwordValidator.Validate(v))),

            new FieldValidation("Подтверждение", () => ConfirmPasswordInput.Password, v => ValidateConfirmPassword(v))
        };
    }

    public PagesEnum MoveToPage { get; private set; } = PagesEnum.Login;

    private bool IsTouched(string field)
    {
        return field switch
        {
            "Email" => _emailTouched,
            "Пароль" => _passwordTouched,
            "Подтверждение" => _confirmPasswordTouched,
            _ => true
        };
    }

    private void ApplySavedSettings()
    {
        var s = SettingsService.Current;
        if (s.RememberEmail && !string.IsNullOrWhiteSpace(s.LastEmail))
        {
            EmailBox.Text = s.LastEmail;
            RememberCheckBox.IsChecked = true;

            // после загрузки окна — фокус сразу в пароль, чтобы не таб-таб
            Loaded += (_, _) => PasswordInput.Focus();
        }
        else
        {
            Loaded += (_, _) => EmailBox.Focus();
        }
    }
    
    private static string? FirstError(ValidationResult result)
    {
        return result.IsValid ? null : result.Errors[0].ErrorMessage;
    }

    private string? GetCombinedError()
    {
        var errors = new List<string>();

        foreach (var field in _validationFields)
        {
            if (!IsTouched(field.Label)) continue;

            var error = field.Validate(field.GetValue());
            if (error is not null)
                errors.Add(error);
        }

        return errors.Count > 0 ? string.Join(Environment.NewLine, errors) : null;
    }

    private void PasswordInput_LostFocus(object sender, RoutedEventArgs e)
    {
        _passwordTouched = true;
        RefreshHint();
    }

    private void ConfirmPasswordInput_LostFocus(object sender, RoutedEventArgs e)
    {
        if (MoveToPage == PagesEnum.Login) return;
        _confirmPasswordTouched = true;
        RefreshHint();
    }

    private void RefreshHint()
    {
        if (MoveToPage == PagesEnum.Login) return;

        var error = GetCombinedError();

        if (error is null)
        {
            HintTextBlock.Content = "";
            HintTextBlock.Visibility = Visibility.Collapsed;
        }
        else
        {
            HintTextBlock.Content = error;
            HintTextBlock.Visibility = Visibility.Visible;
        }
    }

    private void EmailBox_LostFocus(object sender, RoutedEventArgs e)
    {
        _emailTouched = true;
        RefreshHint();
    }

    private void EmailBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        var email = EmailBox.Text;

        UpdatePlaceholder(email, EmailPlaceholder);
        RefreshHint();
    }

    private void UpdatePlaceholder(string text, TextBlock placeholder)
    {
        placeholder.Visibility = string.IsNullOrEmpty(text)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private string? ValidateConfirmPassword(string confirm)
    {
        if (MoveToPage == PagesEnum.Login) return null;
        if (string.IsNullOrEmpty(confirm)) return "Подтвердите пароль";

        if (confirm != PasswordInput.Password) return "Пароли не совпадают";

        return null;
    }

    private void TryEnter(object sender, RoutedEventArgs e)
    {
        if (MoveToPage == PagesEnum.Register)
        {
            _emailTouched = _passwordTouched = _confirmPasswordTouched = true;

            var error = GetCombinedError();

            if (error is not null)
            {
                HintTextBlock.Content = error;
                HintTextBlock.Visibility = Visibility.Visible;
                return;
            }

            Register();
        }

        if (MoveToPage == PagesEnum.Login)
        {
            string email = EmailBox.Text.Trim();
            string password = PasswordInput.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите Email и пароль");
            }

            try
            {
                using var connection =  DatabaseService.GetConnection();
                using var command = connection.CreateCommand();
                
                command.CommandText = "SELECT Id, PasswordHash, KeySalt FROM Users WHERE Email = @email LIMIT 1;";
                command.Parameters.AddWithValue("@email", email);

                using var reader = command.ExecuteReader();

                if (reader.Read()) // Пользователь найден
                {
                    int userId = reader.GetInt32(0);
                    string storedHash =  reader.GetString(1);
                    string storedSaltBase64 = reader.GetString(2);
                    
                    // Проверяем пароль
                    if(CryptoService.VerifyMasterPassword(password, storedHash))
                    {
                        // Пароль верный! Выводим ключ шифрования для сессии
                        byte[] saltBytes = Convert.FromBase64String(storedSaltBase64);
                        byte[] encryptionKey = CryptoService.DeriveKey(password, saltBytes);

                        // Сохраняем сессию
                        AuthService.SetSession(userId, encryptionKey);

                        // Если бокс "Запомнить меня" активен сохраняем Email чтобы подставить его следующий раз
                        var s = SettingsService.Current;
                        if (RememberCheckBox.IsChecked == true && !string.IsNullOrWhiteSpace(EmailBox.Text))
                        {
                            s.RememberEmail = true;
                            s.LastEmail = EmailBox.Text.Trim();
                        }
                        else
                        {
                            s.RememberEmail = false;
                            s.LastEmail = null;
                        }
                        SettingsService.Save();
                        
                        DialogResult = true;
                    }
                }
                else
                {
                    ShowError("Неверный Email или пароль");
                }
            }
            catch (Exception exception)
            {
                ShowError($"Ошибка при подключении к базе данных: {exception.Message}");
            }

        }
    }
    
    // Вспомогательный метод для вывода ошибки
    private void ShowError(string message)
    {
        HintTextBlock.Content = message;
        HintTextBlock.Visibility = Visibility.Visible;
    }

    private void RegisterLink_OnClick(object sender, RoutedEventArgs e)
    {
        MoveToPage = PagesEnum.Register;
        ChangeRegVisibility();
    }

    private void ChangeRegVisibility()
    {
        if (MoveToPage == PagesEnum.Register)
        {
            _confirmPasswordTouched = true;

            ConfirmPasswordInput.Visibility = Visibility.Visible;

            HeaderButton.Visibility = Visibility.Visible;
            LinksPanel.Visibility = Visibility.Collapsed;
            HintTextBlock.Visibility = Visibility.Visible;
            ClearFields();
        }
        else if (MoveToPage == PagesEnum.Login)
        {
            _confirmPasswordTouched = false;

            ConfirmPasswordInput.Visibility = Visibility.Collapsed;

            HeaderButton.Visibility = Visibility.Hidden;
            LinksPanel.Visibility = Visibility.Visible;
            HintTextBlock.Visibility = Visibility.Collapsed;
            ClearFields();
        }
    }

    private void ClearFields()
    {
        EmailBox.Clear();
        PasswordInput.Password = "";
        ConfirmPasswordInput.Password = "";
    }

    private void HeaderButton_OnClick(object sender, RoutedEventArgs e)
    {
        MoveToPage = PagesEnum.Login;
        ChangeRegVisibility();
    }

    private void Register()
    {
        string email = EmailBox.Text.Trim();
        string password = PasswordInput.Password;

        try
        {
            // 1. Хешируем мастер-пароль (BCrypt сам сгенерирует соль для хеша)
            string passwordHash = CryptoService.HashMasterPassword(password);

            // 2. Генерируем соль для PBKDF2 (из неё потом будет создан AES-ключ для паролей)
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            string keySaltBase64 = Convert.ToBase64String(saltBytes);

            // 3. Сохраняем в базу
            using var connection = DatabaseService.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = """
                                  INSERT INTO Users (Email, PasswordHash, KeySalt, CreatedAt)
                                  VALUES (@email, @hash, @salt, @createdAt);
                                  """;

            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@hash", passwordHash);
            command.Parameters.AddWithValue("@salt", keySaltBase64);
            command.Parameters.AddWithValue("@createdAt", DateTime.UtcNow.ToString("O"));

            command.ExecuteNonQuery();

            // 4. Успешная регистрация!
            // Возвращаем пользователя на страницу входа
            MoveToPage = PagesEnum.Login;
            ChangeRegVisibility();

            // Показываем сообщение об успехе
            HintTextBlock.Content = "Регистрация прошла успешно! Войдите в аккаунт.";
            HintTextBlock.Visibility = Visibility.Visible;

            // Предзаполняем Email на форме входа, чтобы пользователю не вводить его заново
            EmailBox.Text = email;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // 19 = Ошибка ограничения (UNIQUE)
        {
            // Пользователь с таким email уже существует
            HintTextBlock.Content = "Пользователь с таким Email уже зарегистрирован.";
            HintTextBlock.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            // Любая другая ошибка (проблемы с диском, БД и т.д.)
            HintTextBlock.Content = $"Ошибка при регистрации: {ex.Message}";
            HintTextBlock.Visibility = Visibility.Visible;
        }
    }

    #region debug 
    
    private void LoginView_KeyDown(object sender, KeyEventArgs e)
    {
        #if DEBUG
            if (e.Key == Key.X)
            {
                AutoLogin.FillAndLogin(this);
                e.Handled = true;
            }
        #endif
    }
    
    /// <summary>Точка входа для читов/автологина/тестов. Не для UI.</summary>
    public void TriggerLogin()
    {
        TryEnter(ActionButton, new RoutedEventArgs());
    }

    #endregion
}
