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
    
    public LoginView()
    {
        InitializeComponent();

        _validationFields = new[]
        {
            new FieldValidation("Email", () => EmailBox.Text, v => FirstError(_emailValidator.Validate(v))),
            
            new FieldValidation("Пароль", () => PasswordInput.Password, v => FirstError(_passwordValidator.Validate(v))),
            
            new FieldValidation("Подтверждение", () => ConfirmPasswordInput.Password, v => ValidateConfirmPassword(v)),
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
        string email = EmailBox.Text;
        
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
        
    }
    
}