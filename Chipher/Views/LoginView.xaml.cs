using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Reflection;
using System.Windows.Controls;
using Chipher.Helpers;
using FluentValidation;

namespace Chipher.Views;

public partial class LoginView
{
    private readonly record struct FieldValidation(
        string Label,
        Func<string> GetValue,
        Func<string, string?> Validate
    );

    public enum PagesEnum
    {
        Login,
        Register
    }
    
    private PagesEnum _moveToPage = PagesEnum.Login;

    public PagesEnum MoveToPage
    {
        get => _moveToPage;
        private set =>  _moveToPage = value;
    }
    
    private readonly FieldValidation[] _validationFields;
    
    private bool _emailTouched;
    private bool _passwordTouched;
    private bool _confirmPasswordTouched;
    
    private readonly EmailValidator _emailValidator = new EmailValidator();
    private readonly PasswordValidator _passwordValidator = new PasswordValidator();
    
    private bool _isUpdatingPassword;

    private static readonly ImageSource HideEyeIcon = new BitmapImage(
        new Uri("pack://application:,,,/Chipher;component/Resources/Images/UI/hideEye.png"));
    
    private static readonly ImageSource ShowEyeIcon = new BitmapImage(
        new Uri("pack://application:,,,/Chipher;component/Resources/Images/UI/showEye.png"));
    
    public LoginView()
    {
        InitializeComponent();

        _validationFields = new[]
        {
            new FieldValidation("Email",  () => EmailBox.Text,                      v => FirstError(_emailValidator.Validate(v))),
            new FieldValidation("Пароль", () => PasswordBox.Password,               v => FirstError(_passwordValidator.Validate(v))),
            new FieldValidation("Подтверждение", () => ConfirmPasswordBox.Password, v => ValidateConfirmPassword(v)),
        };
    }

    private bool IsTouched(string field) => field switch
    {
        "Email"  => _emailTouched,
        "Пароль" => _passwordTouched,
        "Подтверждение" => _confirmPasswordTouched,
        _ => true
    };
    
    private static string? FirstError(FluentValidation.Results.ValidationResult result)
        => result.IsValid ? null : result.Errors[0].ErrorMessage;
    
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
    
    private void TogglePasswordVisibility(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
            return;

        var (passwordBox, textBox, eyeImage) = (button.Tag as string) switch
        {
            "Password" => (PasswordBox, PasswordTextBox, EyeImage),
            "ConfirmPassword" => (ConfirmPasswordBox, ConfirmPasswordTextBox, HideEyeImage),
            _ => (null, null, null)
        };
        
        if(passwordBox is null ||  textBox is null || eyeImage is null)
            return;

        bool show = passwordBox.Visibility == Visibility.Visible;

        if (show)
        {
            SyncPasswordToTextBox(passwordBox, textBox);
            
            passwordBox.Visibility = Visibility.Collapsed;
            textBox.Visibility = Visibility.Visible;

            textBox.Focus();
            textBox.CaretIndex = textBox.Text.Length;

            eyeImage.Source = ShowEyeIcon;
        }
        else
        {
            textBox.Visibility = Visibility.Collapsed;
            passwordBox.Visibility = Visibility.Visible;

            passwordBox.Focus();

            eyeImage.Source = HideEyeIcon;
        }
    }
    

    private void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        SyncPasswordToTextBox(PasswordBox, PasswordTextBox);
        
        string text = PasswordTextBox.Visibility == Visibility.Visible
            ? PasswordTextBox.Text
            : PasswordBox.Password;
        
        UpdatePlaceholder(text, PasswordPlaceholder);

        RefreshHint();
    }

    private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        SyncPasswordToTextBox(ConfirmPasswordBox, ConfirmPasswordTextBox);
        
        string text = ConfirmPasswordTextBox.Visibility == Visibility.Visible
            ? ConfirmPasswordTextBox.Text
            : ConfirmPasswordBox.Password;
        
        UpdatePlaceholder(text, ConfirmPasswordPlaceholder);
    }

    private void ConfirmPasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        SyncTextBoxToPassword(ConfirmPasswordTextBox, ConfirmPasswordBox);
        
        string text = ConfirmPasswordTextBox.Visibility == Visibility.Visible
            ? ConfirmPasswordTextBox.Text
            : ConfirmPasswordBox.Password;
        
        UpdatePlaceholder(text, ConfirmPasswordPlaceholder);
    }
    
    private void EmailBox_LostFocus(object sender, RoutedEventArgs e)
    {
        _emailTouched = true;
        RefreshHint();
    }

    private void PasswordBox_LostFocus(object sender, RoutedEventArgs e)
    {
        _passwordTouched = true;
        RefreshHint();
    }
    
    private void EmailBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        string email = EmailBox.Text;
        
        UpdatePlaceholder(email, EmailPlaceholder);
        RefreshHint();
    }
    
    private void ConfirmPasswordBox_OnLostFocus(object sender, RoutedEventArgs e)
    {
        if (MoveToPage == PagesEnum.Login) return;
        
        _confirmPasswordTouched = true;
        RefreshHint();
    }
    
    private void SyncPasswordToTextBox(PasswordBox passwordBox, TextBox textBox)
    {
        if (_isUpdatingPassword)
            return;

        try
        {
            _isUpdatingPassword = true;
            textBox.Text = passwordBox.Password;
        }
        finally
        {
            _isUpdatingPassword = false;
        }
    }

    private void SyncTextBoxToPassword(TextBox textBox, PasswordBox passwordBox)
    {
        if (_isUpdatingPassword)
            return;

        try
        {
            _isUpdatingPassword = true;
            passwordBox.Password = textBox.Text;
        }
        finally
        {
            _isUpdatingPassword = false;
        }
    }

    private void UpdatePlaceholder(string text, TextBlock placeholder)
    {
        placeholder.Visibility = string.IsNullOrEmpty(text) 
            ? Visibility.Visible 
            : Visibility.Collapsed;
    }

    private string? ValidateConfirmPassword(string confirm)
    {
        if(MoveToPage == PagesEnum.Login) 
            return null;
        
        if(string.IsNullOrEmpty(confirm)) 
            return "Подтвердите пароль";

        if (confirm != PasswordBox.Password)
            return "Пароли не совпадают";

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
    }

    private void Register()
    {
        
    }

    private void RegisterLink_OnClick(object sender, RoutedEventArgs e)
    {
        MoveToPage = PagesEnum.Register;
        ChangeRegVisibility();
    }

    private void ChangeRegVisibility()
    {
        
        // Текущая страница Register -> переходим на Login
        if(MoveToPage == PagesEnum.Register)
        {
            // На случай, если при переходе «Регистрация» → «Вход» → «Регистрация» флаг может остаться false
            _confirmPasswordTouched = true;
            
            ConfirmPasswordForm.Visibility = Visibility.Visible;
        
            // HeaderButton намеренно Hidden, а не Collapsed —
            // иначе балансир (Binding на ActualWidth) схлопнется и «Вход» сдвинется.
            HeaderButton.Visibility = Visibility.Visible;

            LinksPanel.Visibility = Visibility.Collapsed;

            HintTextBlock.Visibility = Visibility.Visible;

            ClearFields();
        }
        
        // Текущая страница Login -> переходим на Register
        else if (MoveToPage == PagesEnum.Login)
        {
            _confirmPasswordTouched = false;
            
            ConfirmPasswordForm.Visibility = Visibility.Collapsed;
        
            // HeaderButton намеренно Hidden, а не Collapsed —
            // иначе балансир (Binding на ActualWidth) схлопнется и «Вход» сдвинется.
            HeaderButton.Visibility = Visibility.Hidden;

            LinksPanel.Visibility = Visibility.Visible;

            HintTextBlock.Visibility = Visibility.Collapsed;

            ClearFields();
        }
        
    }

    private void ClearFields()
    {
        EmailBox.Clear();
        PasswordBox.Clear();
        ConfirmPasswordBox.Clear();
    }
    
    private void HeaderButton_OnClick(object sender, RoutedEventArgs e)
    {
        MoveToPage = PagesEnum.Login;
        ChangeRegVisibility();
    }
    
}