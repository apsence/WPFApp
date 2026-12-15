using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Chipher.Controls;

public partial class PasswordInput : UserControl
{
    private bool _isPasswordVisible;
    private bool _isUpdating;

    public PasswordInput()
    {
        InitializeComponent();
        ApplyLayout();
        UpdatePlaceholder();
    }

    #region Layout

    private void ApplyLayout()
    {
        // Читаем Padding, который передан снаружи (например, 5 0 0 0)
        var baseLeft = InputPadding.Left;
        var baseTop = InputPadding.Top;
        var baseRight = InputPadding.Right;
        var baseBottom = InputPadding.Bottom;

        // Если есть иконка слева, отступ должен быть не меньше 30px, иначе берем базовый (5)
        var left = LeftIcon is not null ? Math.Max(baseLeft, 30) : baseLeft;

        // Справа всегда нужно минимум 40px под кнопку-глаз (35 кнопка + 5 отступ)
        var right = Math.Max(baseRight, 40);

        ComputedPadding = new Thickness(left, baseTop, right, baseBottom);

        // Применяем вычисленный паддинг к внутренним полям
        PART_PasswordBox.Padding = ComputedPadding;
        PART_TextBox.Padding = ComputedPadding;

        // Плейсхолдер сдвигаем на тот же left, чтобы он не наезжал на текст
        // PART_Placeholder.Margin = new Thickness(left, 0, 0, 0);


        // Управляем видимостью иконки
        PART_LeftIcon.Visibility = LeftIcon is not null ? Visibility.Visible : Visibility.Collapsed;

        UpdatePlaceholder();
    }

    #endregion

    #region Toggle Visibility

    private void ToggleEye_Click(object sender, RoutedEventArgs e)
    {
        _isPasswordVisible = !_isPasswordVisible;

        if (_isPasswordVisible)
        {
            PART_PasswordBox.Visibility = Visibility.Collapsed;
            PART_TextBox.Visibility = Visibility.Visible;
            PART_EyeImage.Source = (ImageSource)FindResource("ShowEyeIcon");
            PART_TextBox.Focus();
            PART_TextBox.CaretIndex = PART_TextBox.Text.Length;
        }
        else
        {
            PART_TextBox.Visibility = Visibility.Collapsed;
            PART_PasswordBox.Visibility = Visibility.Visible;
            PART_EyeImage.Source = (ImageSource)FindResource("HideEyeIcon");
            PART_PasswordBox.Focus();
        }

        UpdatePlaceholder();
    }

    #endregion

    public event RoutedEventHandler? LostFocusOnInput;

    private void Input_LostFocus(object sender, RoutedEventArgs e)
    {
        LostFocusOnInput?.Invoke(this, e);
    }

    #region Dependency Properties

    public static readonly DependencyProperty PasswordProperty =
        DependencyProperty.Register(nameof(Password), typeof(string), typeof(PasswordInput),
            new FrameworkPropertyMetadata(string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordChanged));

    public string Password
    {
        get => (string)GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }

    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(PasswordInput),
            new PropertyMetadata(string.Empty, (d, _) => ((PasswordInput)d).UpdatePlaceholder()));

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public static readonly DependencyProperty LeftIconProperty =
        DependencyProperty.Register(nameof(LeftIcon), typeof(ImageSource), typeof(PasswordInput),
            new PropertyMetadata(null, (d, _) => ((PasswordInput)d).ApplyLayout()));

    public ImageSource? LeftIcon
    {
        get => (ImageSource?)GetValue(LeftIconProperty);
        set => SetValue(LeftIconProperty, value);
    }

    public static readonly DependencyProperty PasswordBoxStyleProperty =
        DependencyProperty.Register(nameof(PasswordBoxStyle), typeof(Style), typeof(PasswordInput));

    public Style? PasswordBoxStyle
    {
        get => (Style?)GetValue(PasswordBoxStyleProperty);
        set => SetValue(PasswordBoxStyleProperty, value);
    }

    public static readonly DependencyProperty TextBoxStyleProperty =
        DependencyProperty.Register(nameof(TextBoxStyle), typeof(Style), typeof(PasswordInput));

    public Style? TextBoxStyle
    {
        get => (Style?)GetValue(TextBoxStyleProperty);
        set => SetValue(TextBoxStyleProperty, value);
    }

    public static readonly DependencyProperty ToggleButtonStyleProperty =
        DependencyProperty.Register(nameof(ToggleButtonStyle), typeof(Style), typeof(PasswordInput));

    public Style? ToggleButtonStyle
    {
        get => (Style?)GetValue(ToggleButtonStyleProperty);
        set => SetValue(ToggleButtonStyleProperty, value);
    }

    /// <summary>Вычисляемый Padding для TextBox/PasswordBox. Обновляется при смене LeftIcon.</summary>
    public Thickness ComputedPadding { get; private set; }

    public static readonly DependencyProperty InputPaddingProperty =
        DependencyProperty.Register(
            nameof(InputPadding), typeof(Thickness), typeof(PasswordInput),
            new PropertyMetadata(new Thickness(5, 0, 0, 0), (d, _) => ((PasswordInput)d).ApplyLayout()));

    public Thickness InputPadding
    {
        get => (Thickness)GetValue(InputPaddingProperty);
        set => SetValue(InputPaddingProperty, value);
    }

    #endregion

    #region Sync + Placeholder

    private static void OnPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (PasswordInput)d;
        if (control._isUpdating) return;

        control._isUpdating = true;
        var value = e.NewValue as string ?? string.Empty;
        control.PART_PasswordBox.Password = value;
        control.PART_TextBox.Text = value;
        control._isUpdating = false;

        control.UpdatePlaceholder();
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (_isUpdating) return;
        _isUpdating = true;
        PART_TextBox.Text = PART_PasswordBox.Password;
        Password = PART_PasswordBox.Password;
        _isUpdating = false;
        UpdatePlaceholder();
    }

    private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isUpdating) return;
        _isUpdating = true;
        PART_PasswordBox.Password = PART_TextBox.Text;
        Password = PART_TextBox.Text;
        _isUpdating = false;
        UpdatePlaceholder();
    }

    private void UpdatePlaceholder()
    {
        if (string.IsNullOrEmpty(Placeholder))
        {
            PART_Placeholder.Visibility = Visibility.Collapsed;
            return;
        }

        var text = _isPasswordVisible ? PART_TextBox.Text : PART_PasswordBox.Password;
        PART_Placeholder.Visibility = string.IsNullOrEmpty(text)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    #endregion
}